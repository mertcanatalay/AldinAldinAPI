using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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

public static class CatalogPaging
{
    public const int DefaultPageSize = 24;
    public const int MaxPageSize = 60;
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
