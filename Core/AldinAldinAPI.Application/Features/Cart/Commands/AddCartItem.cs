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

// ---- POST /cart/items   (adet mevcut adede eklenir)
public record AddCartItemCommand(Guid? ListingId, int Quantity, string? Color = null, Guid? ProductId = null) : IRequest<CartDto>;

public class AddCartItemHandler(CartService cart) : IRequestHandler<AddCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(AddCartItemCommand r, CancellationToken ct)
    {
        await cart.AddAsync(r.ListingId, r.ProductId, r.Color, r.Quantity, ct);
        return await cart.ChangedAsync(ct);
    }
}
