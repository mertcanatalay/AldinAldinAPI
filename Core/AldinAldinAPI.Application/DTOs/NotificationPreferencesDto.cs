namespace AldinAldinAPI.Application.DTOs;

public record NotificationPreferencesDto(
    bool OrderEmail, bool OrderSms, bool CampaignEmail, bool CampaignSms, bool PriceAlerts);
