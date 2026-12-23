using System.Globalization;
using AldinAldinAPI.Application.Behaviors;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace AldinAldinAPI.Application;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, string? mediatRLicenseKey = null)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(ServiceRegistration).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.LicenseKey = mediatRLicenseKey;    // MediatR 13+ lisans anahtarı (yoksa sadece uyarı loglanır)
        });

        services.AddScoped<Features.Cart.CartService>();

        services.AddValidatorsFromAssembly(typeof(ServiceRegistration).Assembly);
        ValidatorOptions.Global.LanguageManager.Culture = new CultureInfo("tr");   // hazır mesajlar Türkçe

        return services;
    }
}
