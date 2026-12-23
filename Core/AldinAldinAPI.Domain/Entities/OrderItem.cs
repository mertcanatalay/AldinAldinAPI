using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = null!;
    /// Satın alınan satıcı teklifi (stok buradan düşer / iadede buraya döner)
    public Guid ListingId { get; set; }
    public Listing Listing { get; set; } = null!;
    /// Kalemin içinde gönderildiği mağaza paketi
    public Guid ShipmentId { get; set; }
    public Shipment Shipment { get; set; } = null!;
    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;

    // snapshot
    public string ProductName { get; set; } = null!;
    public string ImageUrl { get; set; } = null!;
    public string? Color { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
