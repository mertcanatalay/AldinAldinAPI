using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Notifications;

// ---- GET /seller/notifications  (ve /notifications)
public record GetMyNotificationsQuery(int Take = 50) : IRequest<List<NotificationDto>>;

public class GetMyNotificationsHandler(INotificationReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyNotificationsQuery, List<NotificationDto>>
{
    public async Task<List<NotificationDto>> Handle(GetMyNotificationsQuery r, CancellationToken ct) =>
        (await read.GetWhere(n => n.UserId == current.RequiredUserId, false)
            .OrderByDescending(n => n.CreatedAt).Take(r.Take).ToListAsync(ct))
        .Select(n => n.ToDto()).ToList();
}

// ---- POST /seller/notifications/read-all
public record MarkAllNotificationsReadCommand : IRequest;

public class MarkAllNotificationsReadHandler(INotificationReadRepository read, ICurrentUserService current)
    : IRequestHandler<MarkAllNotificationsReadCommand>
{
    public Task Handle(MarkAllNotificationsReadCommand r, CancellationToken ct) =>
        // tek UPDATE sorgusu (entity yüklemeden)
        read.GetWhere(n => n.UserId == current.RequiredUserId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true).SetProperty(n => n.UpdatedAt, DateTime.UtcNow), ct);
}
