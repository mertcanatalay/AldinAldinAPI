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
