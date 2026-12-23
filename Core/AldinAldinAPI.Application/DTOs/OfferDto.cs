namespace AldinAldinAPI.Application.DTOs;

/// Bir satıcının ürün için teklifi (ürün detayındaki "Diğer satıcılar")
public record OfferDto(
    Guid ListingId, Guid SellerId, string SellerName, decimal SellerRating, decimal Price, decimal? OldPrice,
    int Stock, bool FreeShipping, bool ShipsToday);
