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

namespace AldinAldinAPI.Application.Features.Returns;

// ---- GET /returns/me?orderNo=&page=&pageSize=   (orderNo: yalnızca o siparişin talepleri — sipariş detayı)
public record GetMyReturnsQuery(string? OrderNo = null, int Page = 1, int PageSize = 10) : IRequest<PagedResult<ReturnRequestDto>>;

public class GetMyReturnsHandler(IReturnRequestReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyReturnsQuery, PagedResult<ReturnRequestDto>>
{
    public async Task<PagedResult<ReturnRequestDto>> Handle(GetMyReturnsQuery r, CancellationToken ct)
    {
        var page = Math.Max(1, r.Page);
        var size = Math.Clamp(r.PageSize, 1, 50);
        var q = read.GetWhere(x => x.UserId == current.RequiredUserId, false);
        if (!string.IsNullOrWhiteSpace(r.OrderNo)) q = q.Where(x => x.OrderItem.Order.OrderNo == r.OrderNo.Trim());

        var total = await q.CountAsync(ct);
        var list = await q.WithDetails().OrderByDescending(x => x.CreatedAt).ThenBy(x => x.Id)
            .Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<ReturnRequestDto>(list.Select(x => x.ToDto()).ToList(), total, page, size);
    }
}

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
