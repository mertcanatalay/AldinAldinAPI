using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products;

// ---- GET /products?category=&search=   ve   GET /stores/{id}/products
public record GetProductsQuery(string? Category = null, string? Search = null, Guid? StoreId = null)
    : IRequest<List<ProductDto>>;

public class GetProductsHandler(IProductReadRepository read) : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetProductsQuery r, CancellationToken ct)
    {
        var q = read.GetWhere(p => p.Status == ProductStatus.Published, false);

        if (!string.IsNullOrWhiteSpace(r.Category)) q = q.Where(p => p.Category.Name == r.Category || (p.Category.Parent != null && p.Category.Parent.Name == r.Category));
        if (r.StoreId is not null) q = q.Where(p => p.StoreId == r.StoreId);
        if (!string.IsNullOrWhiteSpace(r.Search))
        {
            var s = r.Search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Brand.Name.ToLower().Contains(s)
                             || p.Category.Name.ToLower().Contains(s)
                             || (p.Category.Parent != null && p.Category.Parent.Name.ToLower().Contains(s)));
        }

        var list = await q.WithDetails().OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
        return list.Select(p => p.ToDto()).ToList();
    }
}

// ---- GET /seller/products  (satıcının taslak/arşiv dahil tüm ürünleri)
public record GetSellerProductsQuery : IRequest<List<ProductDto>>;

public class GetSellerProductsHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetSellerProductsQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var list = await read.GetWhere(p => p.StoreId == store.Id, false).WithDetails()
            .OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
        return list.Select(p => p.ToDto()).ToList();
    }
}

// ---- GET /products/{id}
public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;

public class GetProductByIdHandler(IProductReadRepository read) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery r, CancellationToken ct)
    {
        var product = await read.GetWhere(p => p.Id == r.Id, false).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        return product.ToDto();
    }
}
