using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace AldinAldinAPI.SignalR.Hubs;

/// Tek hub: istemci yalnızca dinler, sunucu kullanıcıya özel olay gönderir (Clients.User = JWT NameIdentifier).
/// Olaylar: "notification", "orderUpdated", "cartChanged"  (bkz. RealtimeEvents)
[Authorize]
public class AppHub : Hub;

public static class RealtimeEvents
{
    public const string Notification = "notification";
    public const string OrderUpdated = "orderUpdated";
    public const string CartChanged = "cartChanged";
}
