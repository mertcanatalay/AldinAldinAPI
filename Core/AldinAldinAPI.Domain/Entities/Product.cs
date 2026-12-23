using AldinAldinAPI.Domain.Entities.Common;

namespace AldinAldinAPI.Domain.Entities;

/// <summary>
/// Katalog ürünü: ürünün kendisi (ad, marka, görseller, özellikler, yorumlar). Tek kayıttır.
/// Fiyat, stok ve satış durumu satıcıya özeldir ve <see cref="Listing"/> (satıcı teklifi) içinde tutulur;
/// aynı ürünü birden fazla mağaza kendi teklifiyle satabilir.
/// </summary>
public class Product : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    /// Barkod / GTIN: satıcıların aynı ürünü katalogda bulmasını sağlayan eşleştirme anahtarı
    public string? Barcode { get; set; }
    /// Üretici/distribütör garantisi (ay). null = garanti bilgisi yok (ürün sayfasında rozet gösterilmez)
    public int? WarrantyMonths { get; set; }
    public string Description { get; set; } = null!;

    // denormalize – listelemede hızlı okuma için (tüm satıcıların müşterilerinin yorumları)
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }

    public Guid CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public Guid BrandId { get; set; }
    public Brand Brand { get; set; } = null!;

    /// Ürünü kataloğa ekleyen mağaza: katalog bilgilerini (ad, açıklama, görsel...) yalnızca o düzenleyebilir
    public Guid OwnerStoreId { get; set; }
    public Store OwnerStore { get; set; } = null!;

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
    public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
    public ICollection<ProductColor> Colors { get; set; } = new List<ProductColor>();
    public ICollection<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
}
