using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static NotificationDto ToDto(this Notification n) =>
        new(n.Id, n.Type.ToText(), n.Title, n.Message, n.CreatedAt, n.IsRead, n.Link);

    public static NotificationPreferencesDto ToDto(this NotificationPreference p) =>
        new(p.OrderEmail, p.OrderSms, p.CampaignEmail, p.CampaignSms, p.PriceAlerts);
}
