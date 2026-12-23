using AldinAldinAPI.Application.Abstractions.Cart;
using AldinAldinAPI.Application.Abstractions.Realtime;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AldinAldinAPI.Application.Features.Orders.Commands;

// ---- PATCH /seller/orders/{orderNo}   { status, cargoCompany?, trackingNo? }
public record UpdateOrderStatusCommand(string Status, string? CargoCompany = null, string? TrackingNo = null) : IRequest
{
    public string OrderNo { get; init; } = "";
}

public class UpdateOrderStatusHandler(
    IOrderReadRepository read, IOrderWriteRepository write, IStoreReadRepository storeRead,
    INotificationWriteRepository notificationWrite, ICurrentUserService current, IRealtimeNotifier realtime,
    ILogger<UpdateOrderStatusHandler> logger) : IRequestHandler<UpdateOrderStatusCommand>
{
    public async Task Handle(UpdateOrderStatusCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var order = await read.GetWhere(o => o.OrderNo == r.OrderNo)
                        .Include(o => o.Items).ThenInclude(i => i.Listing).Include(o => o.Shipments)
                        .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Sipariş bulunamadı.");
        // satıcı yalnızca kendi paketini yönetir; diğer satıcıların paketleri etkilenmez
        var shipment = order.Shipments.FirstOrDefault(s => s.StoreId == store.Id)
                       ?? throw new NotFoundException("Sipariş bulunamadı.");

        var status = EnumText.ToOrderStatus(r.Status);
        if (shipment.Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new BusinessException($"'{shipment.Status.ToText()}' durumundaki sipariş güncellenemez.");
        if (status == OrderStatus.Shipped && string.IsNullOrWhiteSpace(r.TrackingNo ?? shipment.TrackingNo))
            throw new BusinessException("Kargoya verilen sipariş için takip numarası zorunludur.");

        // zaten kargodaysa: sadece kargo bilgisi düzeltilir, yeni olay/bildirim oluşmaz
        if (status == shipment.Status)
        {
            if (status != OrderStatus.Shipped || (r.CargoCompany is null && r.TrackingNo is null)) return;
            shipment.CargoCompany = r.CargoCompany ?? shipment.CargoCompany;
            shipment.TrackingNo = r.TrackingNo?.Trim() ?? shipment.TrackingNo;
            await write.SaveAsync(ct);
            return;
        }

        shipment.Status = status;
        var (title, location) = status switch
        {
            OrderStatus.Shipped => ("Kargoya verildi", r.CargoCompany ?? store.City),
            OrderStatus.Delivered => ("Teslim edildi", order.ShippingDistrict + "/" + order.ShippingCity),
            OrderStatus.Cancelled => ("Satıcı tarafından iptal edildi", store.Name),
            _ => ("Sipariş hazırlanıyor", store.City)
        };

        if (status == OrderStatus.Shipped)
        {
            shipment.CargoCompany = r.CargoCompany ?? shipment.CargoCompany;
            shipment.TrackingNo = r.TrackingNo?.Trim() ?? shipment.TrackingNo;
            shipment.ShippedAt = DateTime.UtcNow;
        }
        if (status == OrderStatus.Delivered) shipment.DeliveredAt = DateTime.UtcNow;
        if (status == OrderStatus.Cancelled)
            foreach (var item in order.Items.Where(i => i.ShipmentId == shipment.Id)) item.Listing.Stock += item.Quantity;
        // NOT: ödeme entegrasyonunda satıcı iptalinde yalnızca bu paketin tutarı iade edilmeli

        order.RefreshStatus();
        order.TrackingEvents.Add(new TrackingEvent { Shipment = shipment, Title = title, Location = location, EventDate = DateTime.UtcNow });
        var multi = order.Shipments.Count > 1;
        await notificationWrite.AddAsync(new Notification
        {
            UserId = order.UserId, Type = NotificationType.Order, Title = "Sipariş durumu güncellendi",
            Message = multi
                ? $"#{order.OrderNo} siparişinizdeki {store.Name} paketi: {status.ToText()}"
                : $"#{order.OrderNo} numaralı siparişiniz: {status.ToText()}",
            Link = $"/account/orders/{order.OrderNo}"
        }, ct);

        await write.SaveAsync(ct);
        logger.LogInformation("Sipariş durumu değişti {OrderNo} -> {Status} (mağaza {StoreId})", order.OrderNo, status.ToText(), store.Id);
        // alıcının açık sipariş / kargo takip ekranı kendini yeniler
        await realtime.OrderUpdatedAsync(order.UserId, order.OrderNo, order.Status.ToText(), ct);
    }
}
