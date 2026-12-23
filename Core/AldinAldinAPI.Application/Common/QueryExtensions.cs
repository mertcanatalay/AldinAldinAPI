using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Common;

public static class QueryExtensions
{
    /// Ürün + katalog bilgileri + tüm satıcı teklifleri (mağazalarıyla)
    public static IQueryable<Product> WithDetails(this IQueryable<Product> q) => q
        .Include(p => p.Brand).Include(p => p.Category).ThenInclude(c => c!.Parent)
        .Include(p => p.Listings).ThenInclude(l => l.Store)
        .Include(p => p.Images).Include(p => p.Colors).Include(p => p.Specifications);

    /// Mağazanın bu ürün için açtığı teklif; yoksa 404.
    public static async Task<Listing> GetOwnListingAsync(this IListingReadRepository repo, Guid productId, Guid storeId,
        bool tracking = true, CancellationToken ct = default)
        => await repo.GetSingleAsync(l => l.ProductId == productId && l.StoreId == storeId, tracking, ct)
           ?? throw new NotFoundException("Bu ürün için mağazanızda bir teklif bulunamadı.");

    public static IQueryable<Order> WithDetails(this IQueryable<Order> q) => q
        .Include(o => o.User).Include(o => o.Items).Include(o => o.Shipments).ThenInclude(s => s.Store).Include(o => o.TrackingEvents);

    public static IQueryable<ReturnRequest> WithDetails(this IQueryable<ReturnRequest> q) => q
        .Include(r => r.User).Include(r => r.OrderItem).ThenInclude(i => i.Order);

    /// Giriş yapan satıcının mağazası; mağazası yoksa 403.
    public static async Task<Store> GetByOwnerAsync(this IStoreReadRepository repo, Guid userId,
        bool tracking = false, CancellationToken ct = default)
        => await repo.GetSingleAsync(s => s.OwnerId == userId, tracking, ct)
           ?? throw new ForbiddenException("Bu işlem için bir satıcı mağazanız olmalı.");
}
