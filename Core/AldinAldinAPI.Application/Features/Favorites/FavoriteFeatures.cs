using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Favorites;

// Favori ürüne bağlıdır (satıcı teklifine değil): fiyat/stok her okumada öne çıkan tekliften güncel gelir.

// ---- GET /favorites  (en son eklenen önce; satıştan kalkmış/silinmiş ürünler listelenmez)
public record GetFavoritesQuery : IRequest<List<ProductDto>>;

public class GetFavoritesHandler(IFavoriteReadRepository favRead, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<GetFavoritesQuery, List<ProductDto>>
{
    public Task<List<ProductDto>> Handle(GetFavoritesQuery r, CancellationToken ct) =>
        FavoriteList.LoadAsync(favRead, productRead, current.RequiredUserId, ct);
}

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

// ---- POST /favorites/merge  (girişten önce cihazda tutulan favoriler hesaba aktarılır; güncel listeyi döner)
public record MergeFavoritesCommand(List<Guid> ProductIds) : IRequest<List<ProductDto>>;

public class MergeFavoritesHandler(
    IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<MergeFavoritesCommand, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(MergeFavoritesCommand r, CancellationToken ct)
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
        return await FavoriteList.LoadAsync(favRead, productRead, userId, ct);
    }
}

internal static class FavoriteList
{
    public static async Task<List<ProductDto>> LoadAsync(
        IFavoriteReadRepository favRead, IProductReadRepository productRead, Guid userId, CancellationToken ct)
    {
        var favs = await favRead.GetWhere(f => f.UserId == userId, false)
            .OrderByDescending(f => f.CreatedAt).Select(f => f.ProductId).ToListAsync(ct);
        if (favs.Count == 0) return [];

        var products = await productRead.GetWhere(p => favs.Contains(p.Id), false)
            .Where(Offers.HasPublishedOffer).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);
        return favs.Where(byId.ContainsKey).Select(id => byId[id].ToDto()).ToList();
    }

    /// (UserId, ProductId) benzersiz ve kayıtlar soft-delete edildiği için: daha önce kaldırılmış favori yeniden canlandırılır.
    public static async Task AddAsync(
        IFavoriteReadRepository favRead, IFavoriteWriteRepository favWrite, Guid userId, List<Guid> productIds, CancellationToken ct)
    {
        var rows = await favRead.GetAll().IgnoreQueryFilters()
            .Where(f => f.UserId == userId && productIds.Contains(f.ProductId)).ToListAsync(ct);

        foreach (var id in productIds)
        {
            var row = rows.FirstOrDefault(f => f.ProductId == id);
            if (row is null) await favWrite.AddAsync(new Favorite { UserId = userId, ProductId = id }, ct);
            else if (row.IsDeleted)
            {
                row.IsDeleted = false;
                row.CreatedAt = DateTime.UtcNow; // listede en üste çıksın
            }
        }
    }
}
