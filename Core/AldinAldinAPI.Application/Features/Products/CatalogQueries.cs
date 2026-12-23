using System.Linq.Expressions;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Products;

/// Katalog filtreleri (web katalog / ana sayfa, mobil keşfet). Hepsi isteğe bağlı.
/// Fiyat, kargo ve stok filtreleri kartta gösterilen ÖNE ÇIKAN teklife göre uygulanır (bkz. Offers.Ranked):
/// böylece "ücretsiz kargo" filtresiyle gelen her kartta gerçekten ücretsiz kargo yazar.
public record CatalogFilter
{
    /// Ana kategori ya da alt kategori adı
    public string? Category { get; init; }
    /// Category ana kategoriyse, altındaki alt kategori
    public string? SubCategory { get; init; }
    public string? Search { get; init; }
    public List<string>? Brands { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
    public decimal? MinRating { get; init; }
    public bool FreeShipping { get; init; }
    public bool ShipsToday { get; init; }
    public bool InStock { get; init; }
}

public static class CatalogSort
{
    public const string Recommended = "recommended";
    public const string PriceAsc = "priceAsc";
    public const string PriceDesc = "priceDesc";
    public const string MostReviewed = "mostReviewed";
    public const string Newest = "newest";
}

// ---- GET /products?page=&pageSize=&sort=&category=&subCategory=&search=&brands=&minPrice=&maxPrice=&minRating=&freeShipping=&shipsToday=&inStock=
public record GetCatalogQuery(CatalogFilter Filter, string? Sort, int Page = 1, int PageSize = CatalogPaging.DefaultPageSize)
    : IRequest<PagedResult<ProductDto>>;

public static class CatalogPaging
{
    public const int DefaultPageSize = 24;
    public const int MaxPageSize = 60;
}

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

// ---- GET /products/facets?category=&subCategory=&search=
// Filtre panelindeki seçenekler ve sayıları: kategoriler (aramaya göre), alt kategoriler (seçili ana kategori), markalar
public record GetCatalogFacetsQuery(string? Category, string? SubCategory, string? Search) : IRequest<CatalogFacetsDto>;

public class GetCatalogFacetsHandler(IProductReadRepository read) : IRequestHandler<GetCatalogFacetsQuery, CatalogFacetsDto>
{
    public async Task<CatalogFacetsDto> Handle(GetCatalogFacetsQuery r, CancellationToken ct)
    {
        var searched = Catalog.Base(read).Apply(new CatalogFilter { Search = r.Search });

        var categories = await searched
            .GroupBy(p => p.Category.Parent != null ? p.Category.Parent.Name : p.Category.Name)
            .Select(g => new FacetCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

        var inCategory = searched.Apply(new CatalogFilter { Category = r.Category });
        var subCategories = string.IsNullOrWhiteSpace(r.Category)
            ? []
            : await inCategory.Where(p => p.Category.Parent != null)
                .GroupBy(p => p.Category.Name)
                .Select(g => new FacetCountDto(g.Key, g.Count()))
                .ToListAsync(ct);

        var scoped = inCategory.Apply(new CatalogFilter { SubCategory = r.SubCategory, Category = r.Category });
        var brands = await scoped.GroupBy(p => p.Brand.Name).Select(g => new FacetCountDto(g.Key, g.Count())).ToListAsync(ct);

        return new CatalogFacetsDto(
            await scoped.CountAsync(ct),
            categories.OrderByDescending(c => c.Count).ThenBy(c => c.Name).ToList(),
            subCategories.OrderByDescending(c => c.Count).ThenBy(c => c.Name).ToList(),
            brands.OrderBy(b => b.Name, StringComparer.Create(new System.Globalization.CultureInfo("tr-TR"), true)).ToList());
    }
}

internal static class Catalog
{
    /// Müşteriye görünen ürünler: en az bir yayında teklifi olan
    public static IQueryable<Product> Base(IProductReadRepository read) => read.GetWhere(Offers.HasPublishedOffer, false);

    // Öne çıkan teklifin fiyatı (Offers.Ranked ile aynı sıra) — SQL'e çevrilir; aşağıdaki filtreler de aynı sırayı kullanır
    private static readonly Expression<Func<Product, decimal>> FeaturedPrice = p => p.Listings
        .Where(l => l.Status == ProductStatus.Published)
        .OrderByDescending(l => l.Stock > 0).ThenBy(l => l.Price).ThenByDescending(l => l.ShipsToday).ThenByDescending(l => l.Store.Rating)
        .Select(l => l.Price).FirstOrDefault();

    public static IQueryable<Product> Apply(this IQueryable<Product> q, CatalogFilter f)
    {
        if (!string.IsNullOrWhiteSpace(f.Category))
        {
            var c = f.Category.Trim();
            q = q.Where(p => p.Category.Name == c || (p.Category.Parent != null && p.Category.Parent.Name == c));
            if (!string.IsNullOrWhiteSpace(f.SubCategory))
            {
                var sc = f.SubCategory.Trim();
                q = q.Where(p => p.Category.Name == sc && p.Category.Parent != null && p.Category.Parent.Name == c);
            }
        }
        if (!string.IsNullOrWhiteSpace(f.Search))
        {
            var raw = f.Search.Trim();
            var s = raw.ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Brand.Name.ToLower().Contains(s)
                             || p.Category.Name.ToLower().Contains(s)
                             || (p.Category.Parent != null && p.Category.Parent.Name.ToLower().Contains(s))
                             || p.Barcode == raw);
        }
        var brands = f.Brands?.Where(b => !string.IsNullOrWhiteSpace(b)).Select(b => b.Trim()).Distinct().ToList();
        if (brands is { Count: > 0 }) q = q.Where(p => brands.Contains(p.Brand.Name));
        if (f.MinRating is { } minRating) q = q.Where(p => p.Rating >= minRating);

        // teklif bazlı filtreler: öne çıkan teklife göre
        if (f.MinPrice is { } min) q = q.Where(p => p.Listings
            .Where(l => l.Status == ProductStatus.Published)
            .OrderByDescending(l => l.Stock > 0).ThenBy(l => l.Price).ThenByDescending(l => l.ShipsToday).ThenByDescending(l => l.Store.Rating)
            .Select(l => l.Price).FirstOrDefault() >= min);
        if (f.MaxPrice is { } max) q = q.Where(p => p.Listings
            .Where(l => l.Status == ProductStatus.Published)
            .OrderByDescending(l => l.Stock > 0).ThenBy(l => l.Price).ThenByDescending(l => l.ShipsToday).ThenByDescending(l => l.Store.Rating)
            .Select(l => l.Price).FirstOrDefault() <= max);
        if (f.FreeShipping) q = q.Where(p => p.Listings
            .Where(l => l.Status == ProductStatus.Published)
            .OrderByDescending(l => l.Stock > 0).ThenBy(l => l.Price).ThenByDescending(l => l.ShipsToday).ThenByDescending(l => l.Store.Rating)
            .Select(l => l.FreeShipping).FirstOrDefault());
        if (f.ShipsToday) q = q.Where(p => p.Listings
            .Where(l => l.Status == ProductStatus.Published)
            .OrderByDescending(l => l.Stock > 0).ThenBy(l => l.Price).ThenByDescending(l => l.ShipsToday).ThenByDescending(l => l.Store.Rating)
            .Select(l => l.ShipsToday).FirstOrDefault());
        // öne çıkan teklif stoktaysa ürün stoktadır (stoktaki teklif her zaman önce gelir)
        if (f.InStock) q = q.Where(p => p.Listings.Any(l => l.Status == ProductStatus.Published && l.Stock > 0));
        return q;
    }

    public static IQueryable<Product> Sorted(this IQueryable<Product> q, string? sort) => sort switch
    {
        CatalogSort.PriceAsc => q.OrderBy(FeaturedPrice).ThenBy(p => p.Id),
        CatalogSort.PriceDesc => q.OrderByDescending(FeaturedPrice).ThenBy(p => p.Id),
        CatalogSort.MostReviewed => q.OrderByDescending(p => p.ReviewCount).ThenByDescending(p => p.Rating).ThenBy(p => p.Id),
        // önerilen: şimdilik en yeni (ileride satış / tıklanma verisiyle)
        _ => q.OrderByDescending(p => p.CreatedAt).ThenBy(p => p.Id),
    };
}
