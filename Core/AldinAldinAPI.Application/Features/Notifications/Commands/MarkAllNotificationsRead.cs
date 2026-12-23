using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Notifications.Commands;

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
