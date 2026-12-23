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

// ---- POST /favorites/{productId}
public record AddFavoriteCommand(Guid ProductId) : IRequest;

public class AddFavoriteHandler(
    IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<AddFavoriteCommand>
{
    public async Task Handle(AddFavoriteCommand r, CancellationToken ct)
    {
        if (!await productRead.AnyAsync(p => p.Id == r.ProductId, ct)) throw new NotFoundException("Ürün bulunamadı.");
        await FavoriteList.AddAsync(favRead, favWrite, current.RequiredUserId, [r.ProductId], ct);
        await favWrite.SaveAsync(ct);
    }
}
