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

// ---- GET /seller/products/{id}  (ürün düzenleme formu: satıcının kendi teklifiyle)
public record GetSellerProductQuery(Guid Id) : IRequest<ProductDto>;

public class GetSellerProductHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetSellerProductQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var product = await read.GetWhere(p => p.Id == r.Id, false).WithDetails().FirstOrDefaultAsync(ct)
                      ?? throw new NotFoundException("Ürün bulunamadı.");
        var listing = product.Listings.FirstOrDefault(l => l.StoreId == store.Id)
                      ?? throw new NotFoundException("Bu ürün için mağazanızda bir teklif bulunamadı.");
        return product.ToDto(listing, store.Id);
    }
}

// ---- GET /seller/catalog?q=   (Ürün Ekle: önce katalogda ara; ürün varsa yeni ürün açmak yerine teklif ver)
// Barkod tam eşleşmesi önce gelir; ad / marka içinde arama yapılır. Satıcının zaten sattıkları işaretlenir.
public record SearchCatalogQuery(string Q) : IRequest<List<CatalogMatchDto>>;

public class SearchCatalogHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<SearchCatalogQuery, List<CatalogMatchDto>>
{
    private const int MaxResults = 20;

    public async Task<List<CatalogMatchDto>> Handle(SearchCatalogQuery r, CancellationToken ct)
    {
        var term = r.Q?.Trim() ?? "";
        if (term.Length < 2) return [];
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);

        var s = term.ToLower();
        var list = await read.GetWhere(p => p.Barcode == term || p.Name.ToLower().Contains(s) || p.Brand.Name.ToLower().Contains(s), false)
            .Include(p => p.Brand).Include(p => p.Category).ThenInclude(c => c!.Parent)
            .Include(p => p.Images).Include(p => p.Listings)
            .OrderByDescending(p => p.Barcode == term).ThenBy(p => p.Name)
            .Take(MaxResults).ToListAsync(ct);

        return list.Select(p =>
        {
            var published = p.Listings.Where(l => l.Status == ProductStatus.Published).ToList();
            return new CatalogMatchDto(
                p.Id, p.Name, p.Brand.Name, p.Category.Parent?.Name ?? p.Category.Name,
                p.Category.Parent is null ? null : p.Category.Name, p.MainImage(), p.Barcode,
                published.Count, published.Count == 0 ? null : published.Min(l => l.Price),
                p.Listings.Any(l => l.StoreId == store.Id));
        }).ToList();
    }
}
