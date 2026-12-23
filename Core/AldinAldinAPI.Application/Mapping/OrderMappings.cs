using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    /// Include: User, Items, Shipments(+Store), TrackingEvents (bkz. QueryExtensions.WithDetails).
    /// storeId verilirse (satıcı paneli) yalnızca o mağazanın gönderimi ve kalemleri döner.
    public static OrderDto ToDto(this Order o, Guid? storeId = null)
    {
        var shipments = o.Shipments.Where(s => storeId is null || s.StoreId == storeId).OrderBy(s => s.CreatedAt).ToList();
        var dtos = shipments.Select(s => s.ToDto(o)).ToList();
        var items = dtos.SelectMany(s => s.Items).ToList();
        var events = o.TrackingEvents
            .Where(t => t.ShipmentId is null || shipments.Any(s => s.Id == t.ShipmentId))
            .OrderByDescending(t => t.EventDate).Select(t => t.ToDto(o)).ToList();

        // satıcı: kendi gönderimi; alıcı: genel durum (+ tek gönderimliyse onun kargo bilgisi)
        var own = storeId is null ? (shipments.Count(s => s.Status != OrderStatus.Cancelled) == 1
            ? shipments.First(s => s.Status != OrderStatus.Cancelled) : null) : shipments.FirstOrDefault();
        return new OrderDto(
            o.OrderNo, o.CreatedAt, o.ShippingFullName, o.User.Email!,
            $"{o.ShippingLine}, {o.ShippingDistrict}/{o.ShippingCity}",
            items,
            storeId is null ? o.Total : items.Sum(i => i.UnitPrice * i.Quantity),
            storeId is null ? o.Status.ToText() : (own?.Status ?? o.Status).ToText(),
            o.EstimatedDelivery,
            storeId is null ? o.DeliveredAt : own?.DeliveredAt,
            own?.CargoCompany, own?.TrackingNo, events, dtos, o.ShippingPhone);
    }

    private static ShipmentDto ToDto(this Shipment s, Order o) => new(
        s.Id, s.StoreId, s.Store?.Name ?? "", s.Status.ToText(), s.CargoCompany, s.TrackingNo, s.ShippedAt, s.DeliveredAt,
        o.Items.Where(i => i.ShipmentId == s.Id).Select(i => new OrderItemDto(
            i.ProductId, i.ProductName, i.ImageUrl, i.Quantity, i.UnitPrice, i.ListingId, i.StoreId, s.Store?.Name, s.Status.ToText())).ToList(),
        o.TrackingEvents.Where(t => t.ShipmentId == s.Id).OrderByDescending(t => t.EventDate).Select(t => t.ToDto(o)).ToList());

    // gönderim olaylarında hangi satıcıya ait olduğu başlığa eklenir (çok satıcılı siparişte ayırt edilsin)
    private static TrackingEventDto ToDto(this TrackingEvent t, Order o)
    {
        var store = t.ShipmentId is null || o.Shipments.Count < 2 ? null : o.Shipments.FirstOrDefault(s => s.Id == t.ShipmentId)?.Store?.Name;
        return new TrackingEventDto(store is null ? t.Title : $"{t.Title} ({store})", t.EventDate, t.Location);
    }
}
