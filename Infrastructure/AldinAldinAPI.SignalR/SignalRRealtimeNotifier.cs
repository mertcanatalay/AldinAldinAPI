using AldinAldinAPI.Application.Abstractions.Realtime;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Cart;
using AldinAldinAPI.SignalR.Hubs;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace AldinAldinAPI.SignalR;

public class SignalRRealtimeNotifier(IHubContext<AppHub> hub, ILogger<SignalRRealtimeNotifier> logger) : IRealtimeNotifier
{
    public Task NotificationCreatedAsync(Guid userId, NotificationDto notification, CancellationToken ct = default) =>
        SendAsync(userId, RealtimeEvents.Notification, notification, ct);

    public Task OrderUpdatedAsync(Guid userId, string orderNo, string status, CancellationToken ct = default) =>
        SendAsync(userId, RealtimeEvents.OrderUpdated, new { orderNo, status }, ct);

    public Task CartChangedAsync(Guid userId, CartDto cart, CancellationToken ct = default) =>
        SendAsync(userId, RealtimeEvents.CartChanged, cart, ct);

    private async Task SendAsync(Guid userId, string method, object payload, CancellationToken ct)
    {
        try
        {
            await hub.Clients.User(userId.ToString()).SendAsync(method, payload, ct);
        }
        catch (Exception ex)
        {
            // anlık bildirim "en iyi çaba": asıl işlem (sipariş, sepet...) zaten kaydedildi
            logger.LogWarning(ex, "SignalR {Method} olayı {UserId} kullanıcısına gönderilemedi", method, userId);
        }
    }
}
