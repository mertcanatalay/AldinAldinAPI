namespace AldinAldinAPI.Application.DTOs;

/// Satıcının "Ürün Ekle" adımında katalog araması sonucu
public record CatalogMatchDto(
    Guid Id, string Name, string Brand, string Category, string? SubCategory, string Image, string? Barcode,
    int OfferCount, decimal? LowestPrice, bool AlreadySelling);
