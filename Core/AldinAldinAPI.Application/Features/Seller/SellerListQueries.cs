using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Seller;

// Satıcı paneli listeleri: filtre + arama + sayfalama sunucuda.
// Counts: sekme/filtre düğmelerindeki sayılar (arama dikkate alınır, sekme filtresi alınmaz). "Tümü" anahtarı toplamdır.

public static class SellerPaging
{
    public const int DefaultPageSize = 20;
    public const int MaxPageSize = 100;
    public const string All = "Tümü";

    internal static (int Page, int Size) Normalize(int page, int size) => (Math.Max(1, page), Math.Clamp(size, 1, MaxPageSize));

    internal static string? Term(string? search) => string.IsNullOrWhiteSpace(search) ? null : search.Trim().ToLower();

    internal static Dictionary<string, int> WithAll(this Dictionary<string, int> counts)
    {
        counts[All] = counts.Values.Sum();
        return counts;
    }
}

// ---- GET /seller/summary  (menü rozetleri ve bildirim zili: tüm listeleri çekmeden)
public record GetSellerSummaryQuery : IRequest<SellerSummaryDto>;

public class GetSellerSummaryHandler(
    IShipmentReadRepository shipmentRead, IReturnRequestReadRepository returnRead, IReviewReadRepository reviewRead,
    INotificationReadRepository notificationRead, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerSummaryQuery, SellerSummaryDto>
{
    public async Task<SellerSummaryDto> Handle(GetSellerSummaryQuery r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var store = await storeRead.GetByOwnerAsync(userId, ct: ct);
        return new SellerSummaryDto(
            await shipmentRead.GetWhere(s => s.StoreId == store.Id && s.Status == OrderStatus.Preparing, false).CountAsync(ct),
            await returnRead.GetWhere(x => x.OrderItem.StoreId == store.Id && x.Status == ReturnStatus.Requested, false).CountAsync(ct),
            await reviewRead.GetWhere(x => x.SellerReply == null, false).OfStore(store.Id).CountAsync(ct),
            await notificationRead.GetWhere(n => n.UserId == userId && !n.IsRead, false).CountAsync(ct));
    }
}

// ---- GET /seller/orders?status=&search=&page=&pageSize=   (durum: satıcının kendi paketinin durumu)
public record GetSellerOrdersPageQuery(string? Status, string? Search, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<OrderDto>>;

public class GetSellerOrdersPageHandler(
    IOrderReadRepository read, IShipmentReadRepository shipmentRead, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerOrdersPageQuery, PagedResult<OrderDto>>
{
    public async Task<PagedResult<OrderDto>> Handle(GetSellerOrdersPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var term = SellerPaging.Term(r.Search);

        // her siparişte mağazanın tek paketi var: sayım ve filtre paket üzerinden
        var shipments = shipmentRead.GetWhere(s => s.StoreId == store.Id, false);
        if (term is not null)
            shipments = shipments.Where(s => s.Order.OrderNo.ToLower().Contains(term) || s.Order.ShippingFullName.ToLower().Contains(term));

        var counts = (await shipments.GroupBy(s => s.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key.ToText(), x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Status) && r.Status != SellerPaging.All)
        {
            var status = EnumText.ToOrderStatus(r.Status);
            shipments = shipments.Where(s => s.Status == status);
        }

        var total = await shipments.CountAsync(ct);
        var ids = await shipments.OrderByDescending(s => s.Order.CreatedAt).ThenBy(s => s.OrderId)
            .Skip((page - 1) * size).Take(size).Select(s => s.OrderId).ToListAsync(ct);
        var orders = ids.Count == 0 ? [] : await read.GetWhere(o => ids.Contains(o.Id), false).WithDetails().ToListAsync(ct);
        var byId = orders.ToDictionary(o => o.Id);

        return new PagedResult<OrderDto>(ids.Where(byId.ContainsKey).Select(id => byId[id].ToDto(store.Id)).ToList(), total, page, size, counts);
    }
}

// ---- GET /seller/products?category=&search=&sort=(stock)&page=&pageSize=   (satıcının teklifleri; taslak/arşiv dahil)
public record GetSellerProductsPageQuery(string? Category, string? Search, string? Sort, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductDto>>;

public class GetSellerProductsPageHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductsPageQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetSellerProductsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var sid = store.Id;
        var term = SellerPaging.Term(r.Search);

        var q = read.GetWhere(p => p.Listings.Any(l => l.StoreId == sid), false);
        if (term is not null)
            q = q.Where(p => p.Name.ToLower().Contains(term) || p.Listings.Any(l => l.StoreId == sid && l.Sku.ToLower().Contains(term)));

        var counts = (await q.GroupBy(p => p.Category.Parent != null ? p.Category.Parent.Name : p.Category.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key, x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Category) && r.Category != SellerPaging.All)
        {
            var c = r.Category.Trim();
            q = q.Where(p => p.Category.Name == c || (p.Category.Parent != null && p.Category.Parent.Name == c));
        }

        var total = await q.CountAsync(ct);
        var sorted = r.Sort == "stock"
            // kritik stok: en az stoklu teklif önce
            ? q.OrderBy(p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.Stock).FirstOrDefault()).ThenBy(p => p.Id)
            : q.OrderByDescending(p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.CreatedAt).FirstOrDefault()).ThenBy(p => p.Id);
        var ids = await sorted.Skip((page - 1) * size).Take(size).Select(p => p.Id).ToListAsync(ct);
        var products = ids.Count == 0 ? [] : await read.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);

        var items = ids.Where(byId.ContainsKey)
            .Select(id => byId[id])
            .Select(p => p.ToDto(p.Listings.First(l => l.StoreId == sid), sid)).ToList();
        return new PagedResult<ProductDto>(items, total, page, size, counts);
    }
}

// ---- GET /seller/reviews?filter=(Yanıt Bekleyen|Düşük Puanlı)&page=&pageSize=
public record GetSellerReviewsPageQuery(string? Filter, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductReviewDto>>;

public class GetSellerReviewsPageHandler(IReviewReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerReviewsPageQuery, PagedResult<ProductReviewDto>>
{
    public const string Unanswered = "Yanıt Bekleyen";
    public const string LowRated = "Düşük Puanlı";

    public async Task<PagedResult<ProductReviewDto>> Handle(GetSellerReviewsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var all = read.GetWhere(x => true, false).OfStore(store.Id);

        var counts = new Dictionary<string, int>
        {
            [SellerPaging.All] = await all.CountAsync(ct),
            [Unanswered] = await all.CountAsync(x => x.SellerReply == null, ct),
            [LowRated] = await all.CountAsync(x => x.Rating <= 3, ct),
        };
        var average = counts[SellerPaging.All] == 0 ? 0 : await all.AverageAsync(x => (decimal)x.Rating, ct);

        var q = r.Filter switch
        {
            Unanswered => all.Where(x => x.SellerReply == null),
            LowRated => all.Where(x => x.Rating <= 3),
            _ => all,
        };
        var total = await q.CountAsync(ct);
        var list = await q.Include(x => x.User).Include(x => x.Product).ThenInclude(p => p.Images)
            .OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);

        return new PagedResult<ProductReviewDto>(list.Select(x => x.ToProductReviewDto()).ToList(), total, page, size, counts, Math.Round(average, 1));
    }
}

// ---- GET /seller/returns?status=&search=&page=&pageSize=
public record GetSellerReturnsPageQuery(string? Status, string? Search, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ReturnRequestDto>>;

public class GetSellerReturnsPageHandler(IReturnRequestReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerReturnsPageQuery, PagedResult<ReturnRequestDto>>
{
    public async Task<PagedResult<ReturnRequestDto>> Handle(GetSellerReturnsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var term = SellerPaging.Term(r.Search);

        var q = read.GetWhere(x => x.OrderItem.StoreId == store.Id, false);
        if (term is not null)
            q = q.Where(x => x.OrderItem.Order.OrderNo.ToLower().Contains(term) || x.OrderItem.ProductName.ToLower().Contains(term)
                             || (x.User.FirstName + " " + x.User.LastName).ToLower().Contains(term));

        var counts = (await q.GroupBy(x => x.Status).Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key.ToText(), x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Status) && r.Status != SellerPaging.All)
        {
            var status = EnumText.ToReturnStatus(r.Status);
            q = q.Where(x => x.Status == status);
        }

        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<ReturnRequestDto>(list.Select(x => x.ToDto()).ToList(), total, page, size, counts);
    }
}

// ---- GET /seller/notifications?unread=&page=&pageSize=
public record GetSellerNotificationsPageQuery(bool UnreadOnly, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<NotificationDto>>;

public class GetSellerNotificationsPageHandler(INotificationReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetSellerNotificationsPageQuery, PagedResult<NotificationDto>>
{
    public const string Unread = "Okunmamış";

    public async Task<PagedResult<NotificationDto>> Handle(GetSellerNotificationsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var userId = current.RequiredUserId;
        var all = read.GetWhere(n => n.UserId == userId, false);
        var counts = new Dictionary<string, int>
        {
            [SellerPaging.All] = await all.CountAsync(ct),
            [Unread] = await all.CountAsync(n => !n.IsRead, ct),
        };

        var q = r.UnreadOnly ? all.Where(n => !n.IsRead) : all;
        var total = r.UnreadOnly ? counts[Unread] : counts[SellerPaging.All];
        var list = await q.OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Id).Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<NotificationDto>(list.Select(n => n.ToDto()).ToList(), total, page, size, counts);
    }
}
