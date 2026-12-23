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

namespace AldinAldinAPI.Application.Features.Orders;

// ---- POST /orders   { addressId, shipping: 'standard'|'sameDay', items: [{ listingId, quantity, color? }] }
// Kalem satıcı teklifine bağlıdır; yalnızca productId gelirse (eski istemci) ürünün öne çıkan teklifi kullanılır.
public record CreateOrderItem(Guid? ListingId, int Quantity, string? Color = null, Guid? ProductId = null);
public record CreateOrderCommand(Guid AddressId, string Shipping, List<CreateOrderItem> Items) : IRequest<CreateOrderResult>;
public record CreateOrderResult(string OrderNo);

public class CreateOrderHandler(
    IOrderReadRepository orderRead, IOrderWriteRepository orderWrite, IAddressReadRepository addressRead,
    IProductReadRepository productRead, IListingReadRepository listingRead, INotificationWriteRepository notificationWrite, ICurrentUserService current,
    ICartStore cartStore, IRealtimeNotifier realtime, ILogger<CreateOrderHandler> logger)
    : IRequestHandler<CreateOrderCommand, CreateOrderResult>
{

    public async Task<CreateOrderResult> Handle(CreateOrderCommand r, CancellationToken ct)
    {
        if (r.Items is not { Count: > 0 }) throw new BusinessException("Sepetiniz boş.");
        if (r.Items.Any(i => i.Quantity <= 0)) throw new BusinessException("Ürün adedi geçersiz.");

        var userId = current.RequiredUserId;
        var address = await addressRead.GetSingleAsync(a => a.Id == r.AddressId && a.UserId == userId, false, ct)
                      ?? throw new BusinessException("Teslimat adresi bulunamadı.");

        // yalnızca productId gelen satırlar -> ürünün öne çıkan teklifi
        var productOnly = r.Items.Where(i => i.ListingId is null && i.ProductId is not null).Select(i => i.ProductId!.Value).Distinct().ToList();
        var featured = productOnly.Count == 0 ? [] : (await productRead.GetWhere(p => productOnly.Contains(p.Id), false)
                .Include(p => p.Listings).ThenInclude(l => l.Store).ToListAsync(ct))
            .Where(p => p.Ranked().Count > 0).ToDictionary(p => p.Id, p => p.Ranked()[0].Id);
        var lines = r.Items.Select(i => (ListingId: i.ListingId ?? (i.ProductId is { } pid && featured.TryGetValue(pid, out var lid) ? lid : Guid.Empty),
            i.Quantity, i.Color)).ToList();

        var ids = lines.Select(i => i.ListingId).Distinct().ToList();
        var listings = await listingRead.GetWhere(l => ids.Contains(l.Id))
            .Include(l => l.Product).ThenInclude(p => p.Images).Include(l => l.Store).ToDictionaryAsync(l => l.Id, ct);

        var order = new Order
        {
            OrderNo = await GenerateOrderNoAsync(ct),
            UserId = userId,
            ShippingFullName = address.FullName, ShippingPhone = address.Phone, ShippingCity = address.City,
            ShippingDistrict = address.District, ShippingPostalCode = address.PostalCode, ShippingLine = address.Line
        };

        // fiyat ve stok her zaman veritabanından; istemciden gelen fiyata güvenilmez
        foreach (var line in lines.GroupBy(i => new { i.ListingId, i.Color }))
        {
            if (!listings.TryGetValue(line.Key.ListingId, out var l) || l.Status != ProductStatus.Published)
                throw new BusinessException("Sepetinizdeki bir ürün artık satışta değil.");

            var qty = line.Sum(i => i.Quantity);
            // aynı teklif farklı renklerle birden çok satırda olabilir: kalan stok satır satır düşer
            if (l.Stock < qty) throw new BusinessException($"'{l.Product.Name}' için yeterli stok yok (kalan: {l.Stock}).");
            l.Stock -= qty;   // Stock >= 0 check constraint'i eşzamanlı satışta eksiye düşmeyi engeller

            // her mağazanın kalemleri o mağazanın gönderimine (paketine) girer
            var shipment = order.Shipments.FirstOrDefault(s => s.StoreId == l.StoreId);
            if (shipment is null) order.Shipments.Add(shipment = new Shipment { StoreId = l.StoreId });

            order.Items.Add(new OrderItem
            {
                ListingId = l.Id, ProductId = l.ProductId, StoreId = l.StoreId, Shipment = shipment, ProductName = l.Product.Name,
                ImageUrl = l.Product.MainImage(), Color = line.Key.Color, Quantity = qty, UnitPrice = l.Price
            });
        }

        var sameDay = string.Equals(r.Shipping, "sameDay", StringComparison.OrdinalIgnoreCase);
        var allFree = order.Items.All(i => listings[i.ListingId].FreeShipping);
        order.SubTotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.ShippingFee = sameDay ? ShippingRules.SameDayFee : ShippingRules.StandardFeeFor(order.SubTotal, allFree);
        order.Total = order.SubTotal + order.ShippingFee - order.Discount;
        order.EstimatedDelivery = DateTime.UtcNow.Date.AddDays(sameDay ? 0 : 3);

        order.TrackingEvents.Add(new TrackingEvent { Title = "Sipariş alındı", Location = "AldinAldin", EventDate = DateTime.UtcNow });
        // ödeme sağlayıcısı entegre edilince burada ödeme başlatılıp sonucuna göre Paid/Failed yapılacak
        order.Payment = new Payment { Amount = order.Total, Status = PaymentStatus.Pending };

        await orderWrite.AddAsync(order, ct);
        await NotifySellersAsync(order, order.Items.Select(i => listings[i.ListingId]).Distinct().ToList(), ct);
        await orderWrite.SaveAsync(ct);
        logger.LogInformation("Sipariş oluşturuldu {OrderNo} {UserId} {Total} TL {ItemCount} kalem", order.OrderNo, userId, order.Total, order.Items.Count);

        // sipariş kesinleşti: sunucu sepetini boşalt (Redis'e ulaşılamazsa sipariş yine geçerli)
        try
        {
            await cartStore.ClearAsync(userId, ct);
            await realtime.CartChangedAsync(userId, new Features.Cart.CartDto([], 0, 0, 0), ct);
        }
        catch (Exception ex) { logger.LogWarning(ex, "Sipariş {OrderNo} sonrası sepet temizlenemedi", order.OrderNo); }

        return new CreateOrderResult(order.OrderNo);
    }

    private async Task NotifySellersAsync(Order order, List<Listing> sold, CancellationToken ct)
    {
        foreach (var store in sold.Select(l => l.Store).DistinctBy(s => s.Id))
            await notificationWrite.AddAsync(new Notification
            {
                UserId = store.OwnerId, Type = NotificationType.Order, Title = "Yeni sipariş",
                Message = $"#{order.OrderNo} numaralı yeni bir sipariş aldınız.", Link = $"/seller/orders/{order.OrderNo}"
            }, ct);

        foreach (var l in sold.Where(l => l.Stock <= l.CriticalStockLevel))
            await notificationWrite.AddAsync(new Notification
            {
                UserId = l.Store.OwnerId, Type = NotificationType.Stock, Title = "Kritik stok",
                Message = $"{l.Product.Name} ürününde {l.Stock} adet kaldı.", Link = $"/seller/products/{l.ProductId}/edit"
            }, ct);
    }

    private async Task<string> GenerateOrderNoAsync(CancellationToken ct)
    {
        while (true)
        {
            var no = $"AA{DateTime.UtcNow:yyMMdd}{Random.Shared.Next(100000, 999999)}";
            if (!await orderRead.AnyAsync(o => o.OrderNo == no, ct)) return no;
        }
    }
}

// ---- POST /orders/{orderNo}/cancel  (müşteri, sadece 'Hazırlanıyor' durumunda)
public record CancelOrderCommand(string OrderNo) : IRequest;

public class CancelOrderHandler(IOrderReadRepository read, IOrderWriteRepository write, ICurrentUserService current)
    : IRequestHandler<CancelOrderCommand>
{
    public async Task Handle(CancelOrderCommand r, CancellationToken ct)
    {
        var order = await read.GetWhere(o => o.OrderNo == r.OrderNo && o.UserId == current.RequiredUserId)
                        .Include(o => o.Items).ThenInclude(i => i.Listing).Include(o => o.Shipments).Include(o => o.Payment)
                        .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Sipariş bulunamadı.");

        // tüm paketler henüz hazırlanıyorsa (hiçbiri kargoya verilmediyse) iptal edilebilir
        var open = order.Shipments.Where(s => s.Status != OrderStatus.Cancelled).ToList();
        if (open.Count == 0 || open.Any(s => s.Status != OrderStatus.Preparing))
            throw new BusinessException("Sadece hazırlanmakta olan siparişler iptal edilebilir.");

        foreach (var s in open) s.Status = OrderStatus.Cancelled;
        foreach (var item in order.Items.Where(i => open.Any(s => s.Id == i.ShipmentId)))
            item.Listing.Stock += item.Quantity;    // stoğu satıcı teklifine geri ver
        order.RefreshStatus();
        if (order.Payment is { Status: PaymentStatus.Paid }) order.Payment.Status = PaymentStatus.Refunded;
        order.TrackingEvents.Add(new TrackingEvent { Title = "Sipariş iptal edildi", Location = "AldinAldin", EventDate = DateTime.UtcNow });

        await write.SaveAsync(ct);
    }
}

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
