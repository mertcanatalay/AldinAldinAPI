using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Users.Commands;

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
