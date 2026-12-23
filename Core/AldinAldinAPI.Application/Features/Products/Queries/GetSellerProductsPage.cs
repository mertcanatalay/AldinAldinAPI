using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Features.Seller;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products;

// ---- GET /seller/products?category=&search=&sort=(stock)&page=&pageSize=   (satıcının teklifleri; taslak/arşiv dahil)
public record GetSellerProductsPageQuery(string? Category, string? Search, string? Sort, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductDto>>;

public class GetSellerProductsPageHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductsPageQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetSellerProductsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var sid = store.Id;
        var term = SellerPaging.Term(r.Search);

        var q = read.GetWhere(p => p.Listings.Any(l => l.StoreId == sid), false);
        if (term is not null)
            q = q.Where(p => p.Name.ToLower().Contains(term) || p.Listings.Any(l => l.StoreId == sid && l.Sku.ToLower().Contains(term)));

        var counts = (await q.GroupBy(p => p.Category.Parent != null ? p.Category.Parent.Name : p.Category.Name)
                .Select(g => new { g.Key, Count = g.Count() }).ToListAsync(ct))
            .ToDictionary(x => x.Key, x => x.Count).WithAll();

        if (!string.IsNullOrWhiteSpace(r.Category) && r.Category != SellerPaging.All)
        {
            var c = r.Category.Trim();
            q = q.Where(p => p.Category.Name == c || (p.Category.Parent != null && p.Category.Parent.Name == c));
        }

        var total = await q.CountAsync(ct);
        var sorted = r.Sort == "stock"
            // kritik stok: en az stoklu teklif önce
            ? q.OrderBy(p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.Stock).FirstOrDefault()).ThenBy(p => p.Id)
            : q.OrderByDescending(p => p.Listings.Where(l => l.StoreId == sid).Select(l => l.CreatedAt).FirstOrDefault()).ThenBy(p => p.Id);
        var ids = await sorted.Skip((page - 1) * size).Take(size).Select(p => p.Id).ToListAsync(ct);
        var products = ids.Count == 0 ? [] : await read.GetWhere(p => ids.Contains(p.Id), false).WithDetails().ToListAsync(ct);
        var byId = products.ToDictionary(p => p.Id);

        var items = ids.Where(byId.ContainsKey)
            .Select(id => byId[id])
            .Select(p => p.ToDto(p.Listings.First(l => l.StoreId == sid), sid)).ToList();
        return new PagedResult<ProductDto>(items, total, page, size, counts);
    }
}
