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

// ---- POST /favorites/merge  (girişten önce cihazda tutulan favoriler hesaba aktarılır; güncel favori Id'lerini döner)
public record MergeFavoritesCommand(List<Guid> ProductIds) : IRequest<List<Guid>>;

public class MergeFavoritesHandler(
    IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<MergeFavoritesCommand, List<Guid>>
{
    public async Task<List<Guid>> Handle(MergeFavoritesCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var wanted = r.ProductIds.Distinct().ToList();
        // var olmayan / silinmiş ürünler atlanır (cihazdaki eski kayıtlar)
        var existing = wanted.Count == 0 ? [] : await productRead.GetWhere(p => wanted.Contains(p.Id), false).Select(p => p.Id).ToListAsync(ct);
        if (existing.Count > 0)
        {
            await FavoriteList.AddAsync(favRead, favWrite, userId, existing, ct);
            await favWrite.SaveAsync(ct);
        }
        return await FavoriteList.IdsAsync(favRead, userId, ct);
    }
}
