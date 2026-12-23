using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AldinAldinAPI.Application.Features.Products.Queries;

// ---- GET /stores/{id}/products?search=&category=&sort=&page=&pageSize=
// Mağaza sayfası: kartlarda ve fiyat sıralamasında o mağazanın kendi teklifi kullanılır. Counts: kategori sayıları
public record GetStoreProductsQuery(Guid StoreId, string? Category, string? Search, string? Sort, int Page = 1, int PageSize = CatalogPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductDto>>;

public class GetStoreProductsHandler(IProductReadRepository read) : IRequestHandler<GetStoreProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetStoreProductsQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, CatalogPaging.MaxPageSize);
        var sid = r.StoreId;

        var q = read.GetWhere(p => p.Listings.Any(l => l.StoreId == sid && l.Status == ProductStatus.Published), false)
            .Apply(new CatalogFilter { Search = r.Search });
        var counts = (await q.GroupBy(p => p.Category.Parent != null ? p.Category.Parent.Name : p.Category.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key, x => x.Count);
        counts["Tümü"] = counts.Values.Sum();
        q = q.Apply(new CatalogFilter { Category = r.Category == "Tümü" ? null : r.Category });

        var total = await q.CountAsync(ct);
        Expression<Func<Product, decimal>> storePrice = p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.Price).FirstOrDefault();
        var sorted = r.Sort switch
        {
            CatalogSort.PriceAsc => q.OrderBy(storePrice).ThenBy(p => p.Id),
            CatalogSort.PriceDesc => q.OrderByDescending(storePrice).ThenBy(p => p.Id),
            CatalogSort.MostReviewed => q.OrderByDescending(p => p.ReviewCount).ThenBy(p => p.Id),
            _ => q.OrderByDescending(p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.CreatedAt).FirstOrDefault()).ThenBy(p => p.Id),
        };
        var ids = await sorted.Skip((page - 1) * size).Take(size).Select(p => p.Id).ToListAsync(ct);
        var products = ids.Count == 0 ? [] : await read.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);
        return new PagedResult<ProductDto>(
            ids.Where(byId.ContainsKey).Select(id => byId[id].ToDto(byId[id].Featured(sid))).ToList(), total, page, size, counts);
    }
}
