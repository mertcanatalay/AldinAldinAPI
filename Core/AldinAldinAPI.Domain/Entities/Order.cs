using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNo { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    /// Genel durum: gönderimlerden hesaplanır (RefreshStatus), listelemede hızlı okuma için saklanır
    public OrderStatus Status { get; set; } = OrderStatus.Preparing;

    // sipariş anındaki adres snapshot (adres sonradan silinse bile korunur)
    public string ShippingFullName { get; set; } = null!;
    public string ShippingPhone { get; set; } = null!;
    public string ShippingCity { get; set; } = null!;
    public string ShippingDistrict { get; set; } = null!;
    public string? ShippingPostalCode { get; set; }
    public string ShippingLine { get; set; } = null!;

    public decimal SubTotal { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }

    public DateTime? EstimatedDelivery { get; set; }
    /// Tüm gönderimler teslim edildiğinde
    public DateTime? DeliveredAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    /// Mağaza başına bir gönderim (kargo bilgisi ve durum burada)
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
    /// Sipariş geneli olaylar (ShipmentId null) + gönderim olayları
    public ICollection<TrackingEvent> TrackingEvents { get; set; } = new List<TrackingEvent>();
    public Payment? Payment { get; set; }

    /// <summary>
    /// Genel durumu gönderimlerden hesaplar: hepsi iptal -> İptal; iptal olmayanların hepsi teslim -> Teslim Edildi;
    /// en az biri yola çıktı -> Kargoda; aksi halde Hazırlanıyor.
    /// </summary>
    public void RefreshStatus()
    {
        var active = Shipments.Where(s => s.Status != OrderStatus.Cancelled).ToList();
        Status = active.Count == 0 ? OrderStatus.Cancelled
            : active.All(s => s.Status == OrderStatus.Delivered) ? OrderStatus.Delivered
            : active.Any(s => s.Status is OrderStatus.Shipped or OrderStatus.Delivered) ? OrderStatus.Shipped
            : OrderStatus.Preparing;
        DeliveredAt = Status == OrderStatus.Delivered ? active.Max(s => s.DeliveredAt) : null;
    }
}
