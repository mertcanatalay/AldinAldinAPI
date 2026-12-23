using System.Globalization;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Orders;

// ---- GET /orders/me?status=&page=&pageSize=
// status: sipariş durumu metni ya da "Devam Eden" (Hazırlanıyor + Kargoda). Counts: durum sayıları + "Devam Eden" + "Tümü"
public record GetMyOrdersQuery(string? Status = null, int Page = 1, int PageSize = 10) : IRequest<PagedResult<OrderDto>>;

public class GetMyOrdersHandler(IOrderReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyOrdersQuery, PagedResult<OrderDto>>
{
    public const string Active = "Devam Eden";

    public async Task<PagedResult<OrderDto>> Handle(GetMyOrdersQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, 50);
        var mine = read.GetWhere(o => o.UserId == current.RequiredUserId, false);

        var byStatus = await mine.GroupBy(o => o.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct);
        var counts = byStatus.ToDictionary(x => x.Key.ToText(), x => x.Count);
        counts[Active] = byStatus.Where(x => x.Key is OrderStatus.Preparing or OrderStatus.Shipped).Sum(x => x.Count);
        counts["Tümü"] = byStatus.Sum(x => x.Count);

        var q = r.Status switch
        {
            null or "" or "Tümü" => mine,
            Active => mine.Where(o => o.Status == OrderStatus.Preparing || o.Status == OrderStatus.Shipped),
            _ => ByStatus(mine, EnumText.ToOrderStatus(r.Status)),
        };
        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(o => o.CreatedAt).ThenBy(o => o.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<OrderDto>(list.Select(o => o.ToDto()).ToList(), total, page, size, counts);
    }

    private static IQueryable<Order> ByStatus(IQueryable<Order> q, OrderStatus status) => q.Where(o => o.Status == status);
}

// ---- GET /orders/{orderNo}  (siparişin sahibi ya da içinde ürünü olan satıcı görebilir)
public record GetOrderByNoQuery(string OrderNo) : IRequest<OrderDto>;

public class GetOrderByNoHandler(IOrderReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetOrderByNoQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByNoQuery r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var order = await read.GetWhere(o => o.OrderNo == r.OrderNo, false).WithDetails().FirstOrDefaultAsync(ct)
                    ?? throw new NotFoundException("Sipariş bulunamadı.");

        if (order.UserId == userId) return order.ToDto();

        var store = await storeRead.GetSingleAsync(s => s.OwnerId == userId, false, ct);
        if (store is not null && order.Items.Any(i => i.StoreId == store.Id)) return order.ToDto(store.Id);

        throw new NotFoundException("Sipariş bulunamadı.");    // başkasının siparişinin varlığını belli etme
    }
}

// ---- GET /seller/dashboard
public record GetDashboardQuery : IRequest<DashboardDto>;

public class GetDashboardHandler(
    IOrderItemReadRepository itemRead, IListingReadRepository listingRead, IStoreReadRepository storeRead,
    ICurrentUserService current) : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    private static readonly CultureInfo Tr = new("tr-TR");

    private record Row(Guid OrderId, DateTime CreatedAt, OrderStatus Status, decimal Amount);

    private static decimal Revenue(List<Row> x) => x.Sum(i => i.Amount);

    private static decimal Basket(List<Row> x)
    {
        var orders = x.Select(i => i.OrderId).Distinct().Count();
        return orders == 0 ? 0 : Math.Round(Revenue(x) / orders, 2);
    }

    private static decimal Change(decimal now, decimal before) =>
        before == 0 ? 0 : Math.Round((now - before) / before * 100, 1);

    public async Task<DashboardDto> Handle(GetDashboardQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var now = DateTime.UtcNow;
        var thisMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var lastMonth = thisMonth.AddMonths(-1);

        // son 2 ayın kalemleri (iptaller hariç)
        // durum = mağazanın kendi paketinin durumu
        var items = await itemRead.GetWhere(i => i.StoreId == store.Id && i.Shipment.Status != OrderStatus.Cancelled
                                                 && i.Order.CreatedAt >= lastMonth, false)
            .Select(i => new Row(i.OrderId, i.Order.CreatedAt, i.Shipment.Status, i.UnitPrice * i.Quantity))
            .ToListAsync(ct);

        var thisMonthRows = items.Where(i => i.CreatedAt >= thisMonth).ToList();
        var previous = items.Where(i => i.CreatedAt < thisMonth).ToList();

        var monthlyRevenue = Revenue(thisMonthRows);
        var averageBasket = Basket(thisMonthRows);

        var active = items.Where(i => i.Status is OrderStatus.Preparing or OrderStatus.Shipped)
            .Select(i => i.OrderId).Distinct().Count();
        var preparing = items.Where(i => i.Status == OrderStatus.Preparing).Select(i => i.OrderId).Distinct().Count();

        // katalog = mağazanın satıcı teklifleri
        var listings = listingRead.GetWhere(l => l.StoreId == store.Id, false);
        var catalogCount = await listings.CountAsync(ct);
        var criticalCount = await listings.CountAsync(l => l.Status == ProductStatus.Published
                                                           && l.Stock <= l.CriticalStockLevel, ct);

        // son 7 gün
        var weekly = Enumerable.Range(0, 7).Select(d => now.Date.AddDays(d - 6)).Select(day =>
            new WeeklyRevenueDto(
                Tr.DateTimeFormat.GetAbbreviatedDayName(day.DayOfWeek),
                items.Where(i => i.CreatedAt.Date == day).Sum(i => i.Amount))).ToList();

        return new DashboardDto(
            monthlyRevenue, Change(monthlyRevenue, Revenue(previous)), active, preparing, catalogCount, criticalCount,
            averageBasket, Change(averageBasket, Basket(previous)), weekly);
    }
}
