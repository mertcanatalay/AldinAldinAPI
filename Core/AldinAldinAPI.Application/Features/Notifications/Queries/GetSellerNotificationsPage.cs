using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Application.Features.Seller;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Notifications;

// ---- GET /seller/notifications?unread=&page=&pageSize=
public record GetSellerNotificationsPageQuery(bool UnreadOnly, int Page = 1, int PageSize = SellerPaging.DefaultPageSize)
    : IRequest<PagedResult<NotificationDto>>;

public class GetSellerNotificationsPageHandler(INotificationReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetSellerNotificationsPageQuery, PagedResult<NotificationDto>>
{
    public const string Unread = "Okunmamış";

    public async Task<PagedResult<NotificationDto>> Handle(GetSellerNotificationsPageQuery r, CancellationToken ct)
    {
        var (page, size) = SellerPaging.Normalize(r.Page, r.PageSize);
        var userId = current.RequiredUserId;
        var all = read.GetWhere(n => n.UserId == userId, false);
        var counts = new Dictionary<string, int>
        {
            [SellerPaging.All] = await all.CountAsync(ct),
            [Unread] = await all.CountAsync(n => !n.IsRead, ct),
        };

        var q = r.UnreadOnly ? all.Where(n => !n.IsRead) : all;
        var total = r.UnreadOnly ? counts[Unread] : counts[SellerPaging.All];
        var list = await q.OrderByDescending(n => n.CreatedAt).ThenBy(n => n.Id).Skip((page - 1) * size).Take(size).ToListAsync(ct);
        return new PagedResult<NotificationDto>(list.Select(n => n.ToDto()).ToList(), total, page, size, counts);
    }
}
