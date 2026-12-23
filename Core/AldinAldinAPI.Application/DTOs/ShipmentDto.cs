namespace AldinAldinAPI.Application.DTOs;

/// Siparişin bir mağazaya düşen paketi: kendi durumu, kargosu ve takip numarasıyla
public record ShipmentDto(
    Guid Id, Guid SellerId, string SellerName, string Status, string? CargoCompany, string? TrackingNo,
    DateTime? ShippedAt, DateTime? DeliveredAt, List<OrderItemDto> Items, List<TrackingEventDto> TrackingEvents);
