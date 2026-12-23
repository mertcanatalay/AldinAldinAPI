using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Seller.Queries;

// ---- GET /seller/summary  (menü rozetleri ve bildirim zili: tüm listeleri çekmeden)
public record GetSellerSummaryQuery : IRequest<SellerSummaryDto>;

public class GetSellerSummaryHandler(
    IShipmentReadRepository shipmentRead, IReturnRequestReadRepository returnRead, IReviewReadRepository reviewRead,
    INotificationReadRepository notificationRead, IStoreReadRepository storeRead, ICurrentUserService current)
    : IRequestHandler<GetSellerSummaryQuery, SellerSummaryDto>
{
    public async Task<SellerSummaryDto> Handle(GetSellerSummaryQuery r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var store = await storeRead.GetByOwnerAsync(userId, ct: ct);
        return new SellerSummaryDto(
            await shipmentRead.GetWhere(s => s.StoreId == store.Id && s.Status == OrderStatus.Preparing, false).CountAsync(ct),
            await returnRead.GetWhere(x => x.OrderItem.StoreId == store.Id && x.Status == ReturnStatus.Requested, false).CountAsync(ct),
            await reviewRead.GetWhere(x => x.SellerReply == null, false).OfStore(store.Id).CountAsync(ct),
            await notificationRead.GetWhere(n => n.UserId == userId && !n.IsRead, false).CountAsync(ct));
    }
}
