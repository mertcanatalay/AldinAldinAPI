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

namespace AldinAldinAPI.Application.Features.Favorites.Commands;

// ---- DELETE /favorites/{productId}  (zaten favoride değilse sessizce geçer)
public record RemoveFavoriteCommand(Guid ProductId) : IRequest;

public class RemoveFavoriteHandler(IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, ICurrentUserService current)
    : IRequestHandler<RemoveFavoriteCommand>
{
    public async Task Handle(RemoveFavoriteCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var fav = await favRead.GetSingleAsync(f => f.UserId == userId && f.ProductId == r.ProductId, ct: ct);
        if (fav is null) return;
        favWrite.Remove(fav);
        await favWrite.SaveAsync(ct);
    }
}
