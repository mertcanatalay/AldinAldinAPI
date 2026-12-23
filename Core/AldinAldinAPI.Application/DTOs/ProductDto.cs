namespace AldinAldinAPI.Application.DTOs;

/// <summary>
/// Katalog ürünü + bir satıcı teklifi. Fiyat/stok/satıcı/SKU/durum alanları <c>ListingId</c> ile belirtilen teklife aittir
/// (katalogda öne çıkan teklif, mağaza sayfasında o mağazanınki, satıcı panelinde satıcının kendi teklifi, sepette sepetteki teklif).
/// Offers: ürünün yayındaki tüm teklifleri (öne çıkma sırasıyla).
/// </summary>
public record ProductDto(
    Guid Id, string Name, string Brand, string Sku, string Category, decimal Price, decimal? OldPrice,
    decimal Rating, int ReviewCount, string Image, int Stock, string Status, bool FreeShipping, bool ShipsToday,
    string Description, Guid SellerId, string SellerName, List<ColorDto> Colors, List<SpecDto> Specs,
    string? SubCategory, List<string> Images,
    Guid? ListingId, string? Barcode, int OfferCount, List<OfferDto> Offers, bool? CanEditCatalog = null,
    int? WarrantyMonths = null);
