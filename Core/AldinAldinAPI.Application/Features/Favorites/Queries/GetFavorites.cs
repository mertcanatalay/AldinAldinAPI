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

namespace AldinAldinAPI.Application.Features.Favorites.Queries;

// Favori ürüne bağlıdır (satıcı teklifine değil): fiyat/stok her okumada öne çıkan tekliften güncel gelir.

// ---- GET /favorites?page=&pageSize=  (en son eklenen önce; satıştan kalkmış/silinmiş ürünler listelenmez)
public record GetFavoritesQuery(int Page = 1, int PageSize = 24) : IRequest<PagedResult<ProductDto>>;

public class GetFavoritesHandler(IFavoriteReadRepository favRead, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<GetFavoritesQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetFavoritesQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, 60);
        var userId = current.RequiredUserId;
        var q = favRead.GetWhere(f => f.UserId == userId && f.Product.Listings.Any(l => l.Status == ProductStatus.Published), false);

        var total = await q.CountAsync(ct);
        var ids = await q.OrderByDescending(f => f.CreatedAt).ThenBy(f => f.Id).Skip((page - 1) * size).Take(size)
            .Select(f => f.ProductId).ToListAsync(ct);
        var products = ids.Count == 0 ? [] : await productRead.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);
        return new PagedResult<ProductDto>(ids.Where(byId.ContainsKey).Select(id => byId[id].ToDto()).ToList(), total, page, size);
    }
}
