namespace AldinAldinAPI.Application.DTOs;

/// <summary>
/// Alıcıya: Status siparişin genel durumu, Shipments tüm satıcı paketleri. CargoCompany/TrackingNo yalnızca
/// tek gönderimli siparişte doludur (eski istemciler için).
/// Satıcıya (storeId ile): kalemler, toplam, durum ve kargo bilgisi yalnızca o mağazanın gönderimine aittir.
/// </summary>
public record OrderDto(
    string OrderNo, DateTime Date, string CustomerName, string CustomerEmail, string Address,
    List<OrderItemDto> Items, decimal Total, string Status, DateTime? EstimatedDelivery, DateTime? DeliveredAt,
    string? CargoCompany, string? TrackingNo, List<TrackingEventDto> TrackingEvents, List<ShipmentDto> Shipments,
    string CustomerPhone);
