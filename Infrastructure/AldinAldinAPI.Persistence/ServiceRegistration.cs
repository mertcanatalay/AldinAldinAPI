using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Persistence.Contexts;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AldinAldinAPI.Persistence;

public static class ServiceRegistration
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AldinAldinDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("PostgreSQL"),
                // çok sayıda Include olan sorgularda kartezyen patlamayı önler
                npgsql => npgsql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));

        // token provider'lar (şifre sıfırlama vb.) için gerekli
        services.AddDataProtection();

        // API (JWT) için cookie'siz Identity: UserManager, RoleManager, SignInManager
        services.AddIdentityCore<User>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                // şifre sıfırlamada uzun link yerine 6 haneli kod (UI: forgot-password -> verify-code -> reset-password)
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultEmailProvider;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<AldinAldinDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();     // şifre sıfırlama / e-posta doğrulama token'ları

        // şifre sıfırlama token'ı 2 saat geçerli
        services.Configure<DataProtectionTokenProviderOptions>(o => o.TokenLifespan = TimeSpan.FromHours(2));

        AddRepositories(services);

        return services;
    }

    // IProductReadRepository -> ProductReadRepository gibi tüm repository'leri otomatik kaydeder
    private static void AddRepositories(IServiceCollection services)
    {
        var implementations = typeof(ServiceRegistration).Assembly.GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false, IsGenericType: false }
                        && t.Namespace == "AldinAldinAPI.Persistence.Repositories");

        foreach (var impl in implementations)
        foreach (var iface in impl.GetInterfaces().Where(i => !i.IsGenericType && i.Name == "I" + impl.Name))
            services.AddScoped(iface, impl);
    }
}
