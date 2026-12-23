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

namespace AldinAldinAPI.Application.Features.Cart.Commands;

// ---- PUT /cart/items    (adet doğrudan ayarlanır, 0 -> siler)
public record UpdateCartItemCommand(Guid? ListingId, int Quantity, string? Color = null, Guid? ProductId = null) : IRequest<CartDto>;

public class UpdateCartItemHandler(CartService cart, ICartStore store) : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(UpdateCartItemCommand r, CancellationToken ct)
    {
        var listing = await cart.GetSellableAsync(r.ListingId, r.ProductId, ct);
        var qty = r.Quantity > 0 ? Math.Min(r.Quantity, listing.Stock) : 0;
        await store.SetQuantityAsync(cart.UserId, listing.Id, CartService.CleanColor(r.Color), qty, ct);
        return await cart.ChangedAsync(ct);
    }
}
