namespace AldinAldinAPI.Application.DTOs;

/// Status: kalemin içinde bulunduğu gönderimin durumu (iade / değerlendirme bu duruma göre açılır)
public record OrderItemDto(Guid ProductId, string Name, string Image, int Quantity, decimal UnitPrice, Guid ListingId, Guid SellerId, string? SellerName, string Status);
