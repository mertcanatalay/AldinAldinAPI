using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class Order : BaseEntity
{
    public string OrderNo { get; set; } = null!;
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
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

    public string? CargoCompany { get; set; }
    public string? TrackingNo { get; set; }
    public DateTime? EstimatedDelivery { get; set; }
    public DateTime? DeliveredAt { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<TrackingEvent> TrackingEvents { get; set; } = new List<TrackingEvent>();
    public Payment? Payment { get; set; }
}
