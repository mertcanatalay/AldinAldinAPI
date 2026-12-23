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
using System.Globalization;

namespace AldinAldinAPI.Application.Features.Orders.Queries;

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
