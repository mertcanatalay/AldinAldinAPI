using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class TrackingEvent : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order Order { get; set; } = null!;
    /// null: sipariş geneli olay (ör. "Sipariş alındı"); dolu: o mağazanın gönderimine ait olay
    public Guid? ShipmentId { get; set; }
    public Shipment? Shipment { get; set; }
    public string Title { get; set; } = null!;
    public string Location { get; set; } = null!;
    public DateTime EventDate { get; set; }
}
