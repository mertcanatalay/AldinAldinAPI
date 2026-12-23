using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Returns.Commands;

// ---- POST /returns   { orderNo, productId, listingId?, reason, note? }
// listingId: aynı ürün siparişte birden fazla satıcıdan alındıysa hangi kalem olduğunu belirtir
public record CreateReturnCommand(string OrderNo, Guid ProductId, string Reason, string? Note, Guid? ListingId = null) : IRequest<ReturnRequestDto>;

public class CreateReturnHandler(
    IReturnRequestReadRepository read, IReturnRequestWriteRepository write, IOrderItemReadRepository itemRead,
    INotificationWriteRepository notificationWrite, ICurrentUserService current)
    : IRequestHandler<CreateReturnCommand, ReturnRequestDto>
{
    private const int ReturnDays = 14;

    public async Task<ReturnRequestDto> Handle(CreateReturnCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var item = await itemRead.GetWhere(i => i.Order.OrderNo == r.OrderNo && i.Order.UserId == userId
                                                && i.ProductId == r.ProductId && (r.ListingId == null || i.ListingId == r.ListingId))
                       .Include(i => i.Order).Include(i => i.Shipment).Include(i => i.Store).FirstOrDefaultAsync(ct)
                   ?? throw new NotFoundException("Siparişte bu ürün bulunamadı.");

        // kalemin paketi teslim edildiyse iade açılır (siparişin diğer paketleri yolda olabilir)
        if (item.Shipment.Status != OrderStatus.Delivered)
            throw new BusinessException("Sadece teslim edilmiş ürünler için iade talebi oluşturulabilir.");
        if (item.Shipment.DeliveredAt < DateTime.UtcNow.AddDays(-ReturnDays))
            throw new BusinessException($"İade süresi ({ReturnDays} gün) dolmuş.");
        if (await read.AnyAsync(x => x.OrderItemId == item.Id && x.Status != ReturnStatus.Rejected, ct))
            throw new BusinessException("Bu ürün için zaten bir iade talebiniz var.");

        var request = new ReturnRequest
        {
            OrderItemId = item.Id, UserId = userId, Reason = EnumText.ToReturnReason(r.Reason), Note = r.Note,
            Quantity = item.Quantity, Amount = item.UnitPrice * item.Quantity
        };
        await write.AddAsync(request, ct);
        await notificationWrite.AddAsync(new Notification
        {
            UserId = item.Store.OwnerId, Type = NotificationType.Return, Title = "Yeni iade talebi",
            Message = $"#{item.Order.OrderNo} siparişindeki {item.ProductName} için iade talebi var.", Link = "/seller/returns"
        }, ct);
        await write.SaveAsync(ct);

        return (await read.GetWhere(x => x.Id == request.Id, false).WithDetails().FirstAsync(ct)).ToDto();
    }
}
