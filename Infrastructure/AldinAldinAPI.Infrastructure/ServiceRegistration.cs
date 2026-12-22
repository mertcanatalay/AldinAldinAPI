using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Infrastructure.Services.Mail;
using AldinAldinAPI.Infrastructure.Services.Token;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AldinAldinAPI.Infrastructure;

public static class ServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TokenOptions>(configuration.GetSection(TokenOptions.SectionName));
        services.AddScoped<ITokenHandler, TokenHandler>();
        services.AddScoped<IMailService, LogMailService>();
        return services;
    }
}
