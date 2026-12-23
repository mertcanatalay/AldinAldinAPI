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

// ---- PATCH /seller/returns/{id}   { status, sellerNote? }
public record UpdateReturnStatusCommand(string Status, string? SellerNote = null) : IRequest
{
    public Guid Id { get; init; }
}

public class UpdateReturnStatusHandler(
    IReturnRequestReadRepository read, IReturnRequestWriteRepository write, IStoreReadRepository storeRead,
    INotificationWriteRepository notificationWrite, ICurrentUserService current) : IRequestHandler<UpdateReturnStatusCommand>
{
    public async Task Handle(UpdateReturnStatusCommand r, CancellationToken ct)
    {
        var store = await storeRead.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var request = await read.GetWhere(x => x.Id == r.Id)
                          .Include(x => x.OrderItem).ThenInclude(i => i.Listing)
                          .Include(x => x.OrderItem).ThenInclude(i => i.Order)
                          .FirstOrDefaultAsync(ct) ?? throw new NotFoundException("İade talebi bulunamadı.");
        if (request.OrderItem.StoreId != store.Id) throw new NotFoundException("İade talebi bulunamadı.");

        var status = EnumText.ToReturnStatus(r.Status);
        var allowed = (request.Status, status) switch
        {
            (ReturnStatus.Requested, ReturnStatus.Approved or ReturnStatus.Rejected) => true,
            (ReturnStatus.Approved, ReturnStatus.Refunded or ReturnStatus.Rejected) => true,
            _ => false
        };
        if (!allowed)
            throw new BusinessException($"'{request.Status.ToText()}' durumundan '{status.ToText()}' durumuna geçilemez.");

        request.Status = status;
        request.SellerNote = r.SellerNote ?? request.SellerNote;
        if (status is ReturnStatus.Refunded or ReturnStatus.Rejected) request.ResolvedAt = DateTime.UtcNow;
        if (status == ReturnStatus.Refunded) request.OrderItem.Listing.Stock += request.Quantity;   // satıcının teklifine geri
        // ödeme sağlayıcısı entegre edilince Refunded'da para iadesi burada tetiklenecek

        await notificationWrite.AddAsync(new Notification
        {
            UserId = request.UserId, Type = NotificationType.Return, Title = "İade talebiniz güncellendi",
            Message = $"{request.OrderItem.ProductName} iade talebi: {status.ToText()}", Link = "/account/returns"
        }, ct);
        await write.SaveAsync(ct);
    }
}
