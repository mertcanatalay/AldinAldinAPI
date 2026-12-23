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
// Katalogda her ürün TEK kart olarak döner; fiyat öne çıkan teklifin (mağaza sayfasında o mağazanın) fiyatıdır.
public record GetProductsQuery(string? Category = null, string? Search = null, Guid? StoreId = null)
    : IRequest<List<ProductDto>>;

public class GetProductsHandler(IProductReadRepository read) : IRequestHandler<GetProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetProductsQuery r, CancellationToken ct)
    {
        var q = read.GetWhere(Offers.HasPublishedOffer, false);

        if (!string.IsNullOrWhiteSpace(r.Category)) q = q.Where(p => p.Category.Name == r.Category || (p.Category.Parent != null && p.Category.Parent.Name == r.Category));
        if (r.StoreId is not null)
            q = q.Where(p => p.Listings.Any(l => l.StoreId == r.StoreId && l.Status == ProductStatus.Published));
        if (!string.IsNullOrWhiteSpace(r.Search))
        {
            var s = r.Search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Brand.Name.ToLower().Contains(s)
                             || p.Category.Name.ToLower().Contains(s)
                             || (p.Category.Parent != null && p.Category.Parent.Name.ToLower().Contains(s))
                             || p.Barcode == r.Search.Trim());
        }

        var list = await q.WithDetails().OrderByDescending(p => p.CreatedAt).ToListAsync(ct);
        return list.Select(p => p.ToDto(r.StoreId is null ? null : p.Featured(r.StoreId))).ToList();
    }
}

// ---- GET /seller/products  (satıcının taslak/arşiv dahil tüm teklifleri; fiyat/stok satıcının kendi teklifi)
public record GetSellerProductsQuery : IRequest<List<ProductDto>>;

public class GetSellerProductsHandler(IProductReadRepository read, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetSellerProductsQuery r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var list = await read.GetWhere(p => p.Listings.Any(l => l.StoreId == store.Id), false).WithDetails()
            .ToListAsync(ct);
        return list
            .Select(p => (Product: p, Listing: p.Listings.First(l => l.StoreId == store.Id)))
            .OrderByDescending(x => x.Listing.CreatedAt)
            .Select(x => x.Product.ToDto(x.Listing, store.Id)).ToList();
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
