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

// ---- POST /orders   { addressId, shipping: 'standard'|'sameDay', items: [{ productId, quantity, color? }] }
public record CreateOrderItem(Guid ProductId, int Quantity, string? Color = null);
public record CreateOrderCommand(Guid AddressId, string Shipping, List<CreateOrderItem> Items) : IRequest<CreateOrderResult>;
public record CreateOrderResult(string OrderNo);

public class CreateOrderHandler(
    IOrderReadRepository orderRead, IOrderWriteRepository orderWrite, IAddressReadRepository addressRead,
    IProductReadRepository productRead, INotificationWriteRepository notificationWrite, ICurrentUserService current,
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

        var ids = r.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await productRead.GetWhere(p => ids.Contains(p.Id))
            .Include(p => p.Images).Include(p => p.Store).ToDictionaryAsync(p => p.Id, ct);

        var order = new Order
        {
            OrderNo = await GenerateOrderNoAsync(ct),
            UserId = userId,
            ShippingFullName = address.FullName, ShippingPhone = address.Phone, ShippingCity = address.City,
            ShippingDistrict = address.District, ShippingPostalCode = address.PostalCode, ShippingLine = address.Line
        };

        // fiyat ve stok her zaman veritabanından; istemciden gelen fiyata güvenilmez
        foreach (var line in r.Items.GroupBy(i => new { i.ProductId, i.Color }))
        {
            if (!products.TryGetValue(line.Key.ProductId, out var p) || p.Status != ProductStatus.Published)
                throw new BusinessException("Sepetinizdeki bir ürün artık satışta değil.");

            var qty = line.Sum(i => i.Quantity);
            if (p.Stock < qty) throw new BusinessException($"'{p.Name}' için yeterli stok yok (kalan: {p.Stock}).");
            p.Stock -= qty;   // Stock >= 0 check constraint'i eşzamanlı satışta eksiye düşmeyi engeller

            order.Items.Add(new OrderItem
            {
                ProductId = p.Id, StoreId = p.StoreId, ProductName = p.Name, ImageUrl = p.MainImage(),
                Color = line.Key.Color, Quantity = qty, UnitPrice = p.Price
            });
        }

        var sameDay = string.Equals(r.Shipping, "sameDay", StringComparison.OrdinalIgnoreCase);
        var allFree = order.Items.All(i => products[i.ProductId].FreeShipping);
        order.SubTotal = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        order.ShippingFee = sameDay ? ShippingRules.SameDayFee : ShippingRules.StandardFeeFor(order.SubTotal, allFree);
        order.Total = order.SubTotal + order.ShippingFee - order.Discount;
        order.EstimatedDelivery = DateTime.UtcNow.Date.AddDays(sameDay ? 0 : 3);

        order.TrackingEvents.Add(new TrackingEvent { Title = "Sipariş alındı", Location = "AldinAldin", EventDate = DateTime.UtcNow });
        // ödeme sağlayıcısı entegre edilince burada ödeme başlatılıp sonucuna göre Paid/Failed yapılacak
        order.Payment = new Payment { Amount = order.Total, Status = PaymentStatus.Pending };

        await orderWrite.AddAsync(order, ct);
        await NotifySellersAsync(order, products.Values, ct);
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

    private async Task NotifySellersAsync(Order order, IEnumerable<Product> products, CancellationToken ct)
    {
        foreach (var store in products.Select(p => p.Store).DistinctBy(s => s.Id))
            await notificationWrite.AddAsync(new Notification
            {
                UserId = store.OwnerId, Type = NotificationType.Order, Title = "Yeni sipariş",
                Message = $"#{order.OrderNo} numaralı yeni bir sipariş aldınız.", Link = $"/seller/orders/{order.OrderNo}"
            }, ct);

        foreach (var p in products.Where(p => p.Stock <= p.CriticalStockLevel))
            await notificationWrite.AddAsync(new Notification
            {
                UserId = p.Store.OwnerId, Type = NotificationType.Stock, Title = "Kritik stok",
                Message = $"{p.Name} ürününde {p.Stock} adet kaldı.", Link = $"/seller/products/{p.Id}/edit"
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
                        .Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
                        .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Sipariş bulunamadı.");

        if (order.Status != OrderStatus.Preparing)
            throw new BusinessException("Sadece hazırlanmakta olan siparişler iptal edilebilir.");

        order.Status = OrderStatus.Cancelled;
        foreach (var item in order.Items) item.Product.Stock += item.Quantity;    // stoğu geri ver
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
        var order = await read.GetWhere(o => o.OrderNo == r.OrderNo).Include(o => o.Items).ThenInclude(i => i.Product)
                        .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("Sipariş bulunamadı.");
        if (order.Items.All(i => i.StoreId != store.Id)) throw new NotFoundException("Sipariş bulunamadı.");

        var status = EnumText.ToOrderStatus(r.Status);
        if (order.Status is OrderStatus.Delivered or OrderStatus.Cancelled)
            throw new BusinessException($"'{order.Status.ToText()}' durumundaki sipariş güncellenemez.");
        if (status == OrderStatus.Shipped && string.IsNullOrWhiteSpace(r.TrackingNo ?? order.TrackingNo))
            throw new BusinessException("Kargoya verilen sipariş için takip numarası zorunludur.");

        // zaten kargodaysa: sadece kargo bilgisi düzeltilir, yeni olay/bildirim oluşmaz
        if (status == order.Status)
        {
            if (status != OrderStatus.Shipped || (r.CargoCompany is null && r.TrackingNo is null)) return;
            order.CargoCompany = r.CargoCompany ?? order.CargoCompany;
            order.TrackingNo = r.TrackingNo?.Trim() ?? order.TrackingNo;
            await write.SaveAsync(ct);
            return;
        }

        // NOT: sipariş birden fazla mağazadan ürün içeriyorsa durum tüm sipariş için değişir.
        // Çok satıcılı senaryoda ileride kalem (OrderItem) bazlı durum takibine geçilmeli.
        order.Status = status;
        var (title, location) = status switch
        {
            OrderStatus.Shipped => ("Kargoya verildi", r.CargoCompany ?? store.City),
            OrderStatus.Delivered => ("Teslim edildi", order.ShippingDistrict + "/" + order.ShippingCity),
            OrderStatus.Cancelled => ("Satıcı tarafından iptal edildi", store.Name),
            _ => ("Sipariş hazırlanıyor", store.City)
        };

        if (status == OrderStatus.Shipped)
        {
            order.CargoCompany = r.CargoCompany ?? order.CargoCompany;
            order.TrackingNo = r.TrackingNo?.Trim() ?? order.TrackingNo;
        }
        if (status == OrderStatus.Delivered) order.DeliveredAt = DateTime.UtcNow;
        if (status == OrderStatus.Cancelled)
            foreach (var item in order.Items) item.Product.Stock += item.Quantity;

        order.TrackingEvents.Add(new TrackingEvent { Title = title, Location = location, EventDate = DateTime.UtcNow });
        await notificationWrite.AddAsync(new Notification
        {
            UserId = order.UserId, Type = NotificationType.Order, Title = "Sipariş durumu güncellendi",
            Message = $"#{order.OrderNo} numaralı siparişiniz: {status.ToText()}", Link = $"/account/orders/{order.OrderNo}"
        }, ct);

        await write.SaveAsync(ct);
        logger.LogInformation("Sipariş durumu değişti {OrderNo} -> {Status} (mağaza {StoreId})", order.OrderNo, status.ToText(), store.Id);
        // alıcının açık sipariş / kargo takip ekranı kendini yeniler
        await realtime.OrderUpdatedAsync(order.UserId, order.OrderNo, status.ToText(), ct);
    }
}
