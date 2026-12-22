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

public record CartLine(Guid ProductId, int Quantity, string? Color = null);

// ---- GET /cart
public record GetCartQuery : IRequest<CartDto>;
// ---- POST /cart/items   (adet mevcut adede eklenir)
public record AddCartItemCommand(Guid ProductId, int Quantity, string? Color = null) : IRequest<CartDto>;
// ---- PUT /cart/items    (adet doğrudan ayarlanır, 0 -> siler)
public record UpdateCartItemCommand(Guid ProductId, int Quantity, string? Color = null) : IRequest<CartDto>;
// ---- DELETE /cart/items/{productId}?color=
public record RemoveCartItemCommand(Guid ProductId, string? Color = null) : IRequest<CartDto>;
// ---- DELETE /cart
public record ClearCartCommand : IRequest<CartDto>;
// ---- POST /cart/merge   (girişte misafir sepeti; adetler toplanır)
public record MergeCartCommand(List<CartLine> Items) : IRequest<CartDto>;

/// Sepet işlemlerinin ortak kısmı: ürün kontrolü ve Redis içeriğini DB'deki güncel ürünlerle birleştirme
public class CartService(ICartStore store, IProductReadRepository products, ICurrentUserService current, IRealtimeNotifier realtime)
{
    public Guid UserId => current.RequiredUserId;

    public static string? CleanColor(string? color) => string.IsNullOrWhiteSpace(color) ? null : color.Trim();

    /// Satıştaki ürünü getirir; yoksa 400
    public async Task<Product> GetSellableAsync(Guid productId, CancellationToken ct) =>
        await products.GetSingleAsync(p => p.Id == productId && p.Status == ProductStatus.Published, false, ct)
        ?? throw new BusinessException("Ürün satışta değil.");

    public async Task<CartDto> BuildAsync(CancellationToken ct)
    {
        var entries = await store.GetAsync(UserId, ct);
        if (entries.Count == 0) return new CartDto([], 0, 0, 0);

        var ids = entries.Select(e => e.ProductId).Distinct().ToList();
        var map = await products.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToDictionaryAsync(p => p.Id, ct);

        var items = new List<(Product Product, CartEntry Entry)>();
        foreach (var e in entries)
        {
            // satıştan kalkmış / stoğu bitmiş ürünler sepetten düşer, adet stokla sınırlanır
            if (!map.TryGetValue(e.ProductId, out var p) || p.Status != ProductStatus.Published || p.Stock <= 0)
            {
                await store.RemoveAsync(UserId, e.ProductId, e.Color, ct);
                continue;
            }
            var qty = Math.Min(e.Quantity, p.Stock);
            if (qty != e.Quantity) await store.SetQuantityAsync(UserId, e.ProductId, e.Color, qty, ct);
            items.Add((p, e with { Quantity = qty }));
        }

        var subTotal = items.Sum(i => i.Product.Price * i.Entry.Quantity);
        var fee = ShippingRules.StandardFeeFor(subTotal, items.All(i => i.Product.FreeShipping), items.Count == 0);
        return new CartDto(
            items.Select(i => new CartItemDto(i.Product.ToDto(), i.Entry.Color, i.Entry.Quantity)).ToList(),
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
    public async Task AddAsync(Guid productId, string? color, int quantity, CancellationToken ct)
    {
        var p = await GetSellableAsync(productId, ct);
        if (p.Stock <= 0) throw new BusinessException($"'{p.Name}' stokta yok.");
        var total = await store.IncrementAsync(UserId, productId, CleanColor(color), quantity, ct);
        if (total > p.Stock) await store.SetQuantityAsync(UserId, productId, CleanColor(color), p.Stock, ct);
    }
}

public class GetCartHandler(CartService cart) : IRequestHandler<GetCartQuery, CartDto>
{
    public Task<CartDto> Handle(GetCartQuery r, CancellationToken ct) => cart.BuildAsync(ct);
}

public class AddCartItemHandler(CartService cart) : IRequestHandler<AddCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(AddCartItemCommand r, CancellationToken ct)
    {
        await cart.AddAsync(r.ProductId, r.Color, r.Quantity, ct);
        return await cart.ChangedAsync(ct);
    }
}

public class UpdateCartItemHandler(CartService cart, ICartStore store) : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(UpdateCartItemCommand r, CancellationToken ct)
    {
        var qty = r.Quantity;
        if (qty > 0) qty = Math.Min(qty, (await cart.GetSellableAsync(r.ProductId, ct)).Stock);
        await store.SetQuantityAsync(cart.UserId, r.ProductId, CartService.CleanColor(r.Color), qty, ct);
        return await cart.ChangedAsync(ct);
    }
}

public class RemoveCartItemHandler(CartService cart, ICartStore store) : IRequestHandler<RemoveCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(RemoveCartItemCommand r, CancellationToken ct)
    {
        await store.RemoveAsync(cart.UserId, r.ProductId, CartService.CleanColor(r.Color), ct);
        return await cart.ChangedAsync(ct);
    }
}

public class ClearCartHandler(CartService cart, ICartStore store) : IRequestHandler<ClearCartCommand, CartDto>
{
    public async Task<CartDto> Handle(ClearCartCommand r, CancellationToken ct)
    {
        await store.ClearAsync(cart.UserId, ct);
        return await cart.ChangedAsync(ct);
    }
}

public class MergeCartHandler(CartService cart) : IRequestHandler<MergeCartCommand, CartDto>
{
    public async Task<CartDto> Handle(MergeCartCommand r, CancellationToken ct)
    {
        foreach (var line in r.Items.GroupBy(i => new { i.ProductId, Color = CartService.CleanColor(i.Color) }))
        {
            // satışta olmayan ürünler sessizce atlanır: misafir sepeti eski olabilir
            try { await cart.AddAsync(line.Key.ProductId, line.Key.Color, line.Sum(i => i.Quantity), ct); }
            catch (BusinessException) { }
        }
        return await cart.ChangedAsync(ct);
    }
}
