using System.Linq.Expressions;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Application.Common;

/// Satıcı tekliflerinin ortak kuralları: hangisi satışta, hangisi öne çıkar
public static class Offers
{
    /// Müşteriye görünen teklif (yayında). Stokta olmayabilir.
    public static readonly Expression<Func<Listing, bool>> IsPublished = l => l.Status == ProductStatus.Published;

    /// Katalogda listelenecek ürün: en az bir yayında teklifi var
    public static readonly Expression<Func<Product, bool>> HasPublishedOffer =
        p => p.Listings.Any(l => l.Status == ProductStatus.Published);

    /// Müşteriye gösterilecek teklifler, öne çıkma sırasıyla:
    /// stokta olan > en düşük fiyat > bugün kargoda > mağaza puanı.
    public static List<Listing> Ranked(this Product p) => p.Listings
        .Where(l => l.Status == ProductStatus.Published)
        .OrderByDescending(l => l.Stock > 0)
        .ThenBy(l => l.Price)
        .ThenByDescending(l => l.ShipsToday)
        .ThenByDescending(l => l.Store?.Rating ?? 0)
        .ToList();

    /// Ürün kartında / detayında fiyatı gösterilen "öne çıkan" teklif.
    /// preferStoreId verilirse (örn. mağaza sayfası) o mağazanın teklifi seçilir.
    /// Yayında teklif yoksa (taslak ürün önizlemesi) herhangi bir teklif döner.
    public static Listing? Featured(this Product p, Guid? preferStoreId = null) =>
        (preferStoreId is null ? null : p.Listings.FirstOrDefault(l => l.StoreId == preferStoreId))
        ?? p.Ranked().FirstOrDefault()
        ?? p.Listings.OrderBy(l => l.CreatedAt).FirstOrDefault();
}
