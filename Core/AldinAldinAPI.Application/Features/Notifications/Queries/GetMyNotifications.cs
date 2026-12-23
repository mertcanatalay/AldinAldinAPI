using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Notifications.Queries;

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
