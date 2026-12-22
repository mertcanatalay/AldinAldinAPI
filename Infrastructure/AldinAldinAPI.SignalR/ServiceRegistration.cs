using AldinAldinAPI.Application.Abstractions.Realtime;
using AldinAldinAPI.SignalR.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace AldinAldinAPI.SignalR;

public static class ServiceRegistration
{
    /// Hub'ın adresi; JWT, WebSocket isteğinde ?access_token= ile bu yolda okunur
    public const string HubPath = "/hubs/app";

    public static IServiceCollection AddSignalRServices(this IServiceCollection services)
    {
        // birden fazla API sunucusu olursa: .AddStackExchangeRedis(...) ile Redis backplane eklenir
        services.AddSignalR();
        services.AddSingleton<IRealtimeNotifier, SignalRRealtimeNotifier>();
        return services;
    }

    public static IEndpointRouteBuilder MapSignalRHubs(this IEndpointRouteBuilder app)
    {
        app.MapHub<AppHub>(HubPath);
        return app;
    }
}
