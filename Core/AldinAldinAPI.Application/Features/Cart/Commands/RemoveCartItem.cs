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

// ---- DELETE /cart/items/{listingId}?color=
public record RemoveCartItemCommand(Guid ListingId, string? Color = null) : IRequest<CartDto>;

public class RemoveCartItemHandler(CartService cart, ICartStore store) : IRequestHandler<RemoveCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(RemoveCartItemCommand r, CancellationToken ct)
    {
        await store.RemoveAsync(cart.UserId, r.ListingId, CartService.CleanColor(r.Color), ct);
        return await cart.ChangedAsync(ct);
    }
}
