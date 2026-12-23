using AldinAldinAPI.Application.Abstractions.Cart;
using AldinAldinAPI.Application.Abstractions.Realtime;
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

namespace AldinAldinAPI.Application.Features.Cart;

public record CartItemDto(ProductDto Product, string? Color, int Quantity);
public record CartDto(List<CartItemDto> Items, int Count, decimal SubTotal, decimal StandardShippingFee);

/// Sepet satırı satıcı teklifine (ListingId) bağlıdır. Yalnızca ProductId gelirse (eski istemci) ürünün öne çıkan teklifi kullanılır.
public record CartLine(Guid? ListingId, int Quantity, string? Color = null, Guid? ProductId = null);

/// Sepet işlemlerinin ortak kısmı: teklif kontrolü ve Redis içeriğini DB'deki güncel teklif/ürünlerle birleştirme
public class CartService(
    ICartStore store, IProductReadRepository products, IListingReadRepository listings, ICurrentUserService current,
    IRealtimeNotifier realtime)
{
    public Guid UserId => current.RequiredUserId;

    public static string? CleanColor(string? color) => string.IsNullOrWhiteSpace(color) ? null : color.Trim();

    /// Satıştaki teklifi getirir; listingId yoksa ürünün öne çıkan teklifi. Bulunamazsa 400.
    public async Task<Listing> GetSellableAsync(Guid? listingId, Guid? productId, CancellationToken ct)
    {
        Listing? listing = null;
        if (listingId is not null)
            listing = await listings.GetWhere(l => l.Id == listingId, false).Include(l => l.Product).FirstOrDefaultAsync(ct);
        else if (productId is not null)
            listing = (await products.GetWhere(p => p.Id == productId, false).Include(p => p.Listings).ThenInclude(l => l.Store)
                .FirstOrDefaultAsync(ct))?.Ranked().FirstOrDefault();
        if (listing is null || listing.Status != ProductStatus.Published) throw new BusinessException("Ürün satışta değil.");
        return listing;
    }

    public async Task<CartDto> BuildAsync(CancellationToken ct)
    {
        var entries = await store.GetAsync(UserId, ct);
        if (entries.Count == 0) return new CartDto([], 0, 0, 0);

        // teklif -> ürün (katalog bilgileri ve diğer tekliflerle birlikte)
        var ids = entries.Select(e => e.ListingId).Distinct().ToList();
        var productIds = await listings.GetWhere(l => ids.Contains(l.Id), false).Select(l => l.ProductId).Distinct().ToListAsync(ct);
        var listingMap = (await products.GetWhere(p => productIds.Contains(p.Id), false).WithDetails().ToListAsync(ct))
            .SelectMany(p => p.Listings.Select(l => (Listing: l, Product: p)))
            .ToDictionary(x => x.Listing.Id);

        var items = new List<(Product Product, Listing Listing, CartEntry Entry)>();
        foreach (var e in entries)
        {
            // satıştan kalkmış / stoğu bitmiş teklifler sepetten düşer, adet stokla sınırlanır
            if (!listingMap.TryGetValue(e.ListingId, out var x) || x.Listing.Status != ProductStatus.Published || x.Listing.Stock <= 0)
            {
                await store.RemoveAsync(UserId, e.ListingId, e.Color, ct);
                continue;
            }
            var qty = Math.Min(e.Quantity, x.Listing.Stock);
            if (qty != e.Quantity) await store.SetQuantityAsync(UserId, e.ListingId, e.Color, qty, ct);
            items.Add((x.Product, x.Listing, e with { Quantity = qty }));
        }

        var subTotal = items.Sum(i => i.Listing.Price * i.Entry.Quantity);
        var fee = ShippingRules.StandardFeeFor(subTotal, items.All(i => i.Listing.FreeShipping), items.Count == 0);
        return new CartDto(
            items.Select(i => new CartItemDto(i.Product.ToDto(i.Listing), i.Entry.Color, i.Entry.Quantity)).ToList(),
            items.Sum(i => i.Entry.Quantity), subTotal, fee);
    }

    /// Değişiklikten sonra güncel sepeti döner ve kullanıcının diğer cihazlarına/sekmelerine gönderir
    public async Task<CartDto> ChangedAsync(CancellationToken ct)
    {
        var cart = await BuildAsync(ct);
        await realtime.CartChangedAsync(UserId, cart, ct);
        return cart;
    }

    /// Ekleme sonrası adet stoğu aşıyorsa stoğa çeker
    public async Task AddAsync(Guid? listingId, Guid? productId, string? color, int quantity, CancellationToken ct)
    {
        var l = await GetSellableAsync(listingId, productId, ct);
        if (l.Stock <= 0) throw new BusinessException($"'{l.Product.Name}' stokta yok.");
        var total = await store.IncrementAsync(UserId, l.Id, CleanColor(color), quantity, ct);
        if (total > l.Stock) await store.SetQuantityAsync(UserId, l.Id, CleanColor(color), l.Stock, ct);
    }
}
