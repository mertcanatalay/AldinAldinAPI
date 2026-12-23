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

// ---- POST /cart/merge   (girişte misafir sepeti; adetler toplanır)
public record MergeCartCommand(List<CartLine> Items) : IRequest<CartDto>;

public class MergeCartHandler(CartService cart) : IRequestHandler<MergeCartCommand, CartDto>
{
    public async Task<CartDto> Handle(MergeCartCommand r, CancellationToken ct)
    {
        foreach (var line in r.Items.GroupBy(i => new { i.ListingId, i.ProductId, Color = CartService.CleanColor(i.Color) }))
        {
            // satışta olmayan ürünler sessizce atlanır: misafir sepeti eski olabilir
            try { await cart.AddAsync(line.Key.ListingId, line.Key.ProductId, line.Key.Color, line.Sum(i => i.Quantity), ct); }
            catch (BusinessException) { }
        }
        return await cart.ChangedAsync(ct);
    }
}
