using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Users.Queries;

// ---- GET /users/me/notification-preferences
public record GetNotificationPreferencesQuery : IRequest<NotificationPreferencesDto>;

public class GetNotificationPreferencesHandler(INotificationPreferenceReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetNotificationPreferencesQuery, NotificationPreferencesDto>
{
    public async Task<NotificationPreferencesDto> Handle(GetNotificationPreferencesQuery r, CancellationToken ct)
    {
        var pref = await read.GetSingleAsync(p => p.UserId == current.RequiredUserId, false, ct);
        return (pref ?? new NotificationPreference()).ToDto();
    }
}
