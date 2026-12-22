using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class NotificationPreference : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public bool OrderEmail { get; set; } = true;
    public bool OrderSms { get; set; } = true;
    public bool CampaignEmail { get; set; }
    public bool CampaignSms { get; set; }
    public bool PriceAlerts { get; set; }
}
