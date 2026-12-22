using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Users;

// ---- GET /users/me
public record GetMeQuery : IRequest<UserDto>;

public class GetMeHandler(UserManager<User> userManager, ICurrentUserService current) : IRequestHandler<GetMeQuery, UserDto>
{
    public async Task<UserDto> Handle(GetMeQuery r, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(current.RequiredUserId.ToString())
                   ?? throw new UnauthorizedException();
        return user.ToDto(await userManager.GetRolesAsync(user));
    }
}

// ---- PUT /users/me  (e-posta değişikliği ayrı, doğrulamalı bir akış olmalı; burada değiştirilmez)
public record UpdateMeCommand(string? FirstName, string? LastName, string? Phone) : IRequest<UserDto>;

public class UpdateMeHandler(UserManager<User> userManager, ICurrentUserService current) : IRequestHandler<UpdateMeCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateMeCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(current.RequiredUserId.ToString())
                   ?? throw new UnauthorizedException();

        if (!string.IsNullOrWhiteSpace(r.FirstName)) user.FirstName = r.FirstName.Trim();
        if (!string.IsNullOrWhiteSpace(r.LastName)) user.LastName = r.LastName.Trim();
        if (r.Phone is not null) user.PhoneNumber = r.Phone.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) throw new BusinessException(string.Join(" ", result.Errors.Select(e => e.Description)));
        return user.ToDto(await userManager.GetRolesAsync(user));
    }
}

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

// ---- PUT /users/me/notification-preferences
public record UpdateNotificationPreferencesCommand(
    bool OrderEmail, bool OrderSms, bool CampaignEmail, bool CampaignSms, bool PriceAlerts) : IRequest;

public class UpdateNotificationPreferencesHandler(
    INotificationPreferenceReadRepository read, INotificationPreferenceWriteRepository write, ICurrentUserService current)
    : IRequestHandler<UpdateNotificationPreferencesCommand>
{
    public async Task Handle(UpdateNotificationPreferencesCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var pref = await read.GetSingleAsync(p => p.UserId == userId, true, ct);
        if (pref is null)
        {
            pref = new NotificationPreference { UserId = userId };
            await write.AddAsync(pref, ct);
        }
        pref.OrderEmail = r.OrderEmail;
        pref.OrderSms = r.OrderSms;
        pref.CampaignEmail = r.CampaignEmail;
        pref.CampaignSms = r.CampaignSms;
        pref.PriceAlerts = r.PriceAlerts;
        await write.SaveAsync(ct);
    }
}
