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

// ---- GET /products?page=&pageSize=&sort=&category=&subCategory=&search=&brands=&minPrice=&maxPrice=&minRating=&freeShipping=&shipsToday=&inStock=
public record GetCatalogQuery(CatalogFilter Filter, string? Sort, int Page = 1, int PageSize = CatalogPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductDto>>;

public class GetCatalogHandler(IProductReadRepository read) : IRequestHandler<GetCatalogQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetCatalogQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, CatalogPaging.MaxPageSize);

        var q = Catalog.Base(read).Apply(r.Filter);
        var total = await q.CountAsync(ct);

        // önce yalnızca sayfadaki Id'ler (sıralı), sonra o ürünlerin ayrıntıları: Include'lu sorguda Skip/Take yapılmaz
        var ids = await q.Sorted(r.Sort).Skip((page - 1) * size).Take(size).Select(p => p.Id).ToListAsync(ct);
        var products = ids.Count == 0
            ? []
            : await read.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);

        return new PagedResult<ProductDto>(ids.Where(byId.ContainsKey).Select(id => byId[id].ToDto()).ToList(), total, page, size);
    }
}
