using AldinAldinAPI.Application.Abstractions.Cart;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;

namespace AldinAldinAPI.Redis;

public static class ServiceRegistration
{
    public static IServiceCollection AddRedisServices(this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection(RedisOptions.SectionName);
        services.Configure<RedisOptions>(section);
        var options = section.Get<RedisOptions>() ?? new RedisOptions();

        // tek bağlantı tüm uygulama boyunca paylaşılır; Redis kapalıyken de API açılır ve arka planda yeniden bağlanır
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var config = ConfigurationOptions.Parse(options.ConnectionString);
            config.AbortOnConnectFail = false;
            config.ConnectTimeout = 3000;
            config.SyncTimeout = 3000;
            config.AsyncTimeout = 3000;
            return ConnectionMultiplexer.Connect(config);
        });

        services.AddSingleton<ICartStore, RedisCartStore>();
        return services;
    }
}
