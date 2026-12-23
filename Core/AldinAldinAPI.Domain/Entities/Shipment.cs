using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

/// <summary>
/// Siparişin bir mağazaya düşen kısmı (paket). Çok satıcılı siparişte her mağaza kendi kalemlerini
/// kendi kargosuyla, kendi takip numarasıyla gönderir; durum mağaza bazında ilerler.
/// Siparişin genel durumu gönderimlerden hesaplanır (bkz. <see cref="Order.RefreshStatus"/>).
/// </summary>
public class Shipment : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    public OrderStatus Status { get; set; } = OrderStatus.Preparing;
    public string? CargoCompany { get; set; }
    public string? TrackingNo { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<TrackingEvent> TrackingEvents { get; set; } = new List<TrackingEvent>();
}
