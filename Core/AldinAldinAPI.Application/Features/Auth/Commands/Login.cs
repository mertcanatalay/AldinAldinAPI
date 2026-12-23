using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;

namespace AldinAldinAPI.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginHandler(UserManager<User> userManager, ITokenHandler tokenHandler, ILogger<LoginHandler> logger)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(r.Email.Trim());
        if (user is null)
        {
            // e-posta loglanmaz (kişisel veri); deneme sayısı IP üzerinden istek logunda izlenir
            logger.LogWarning("Başarısız giriş: kayıtlı olmayan e-posta");
            throw new UnauthorizedException("E-posta veya şifre hatalı.");
        }

        if (await userManager.IsLockedOutAsync(user))
        {
            logger.LogWarning("Kilitli hesaba giriş denemesi {UserId}", user.Id);
            throw new UnauthorizedException("Çok fazla hatalı deneme. Lütfen 15 dakika sonra tekrar deneyin.");
        }

        if (!await userManager.CheckPasswordAsync(user, r.Password))
        {
            await userManager.AccessFailedAsync(user);      // 5 hatada kilitlenir
            if (await userManager.IsLockedOutAsync(user))
                logger.LogWarning("Hesap kilitlendi (çok fazla hatalı şifre) {UserId}", user.Id);
            else
                logger.LogWarning("Başarısız giriş: hatalı şifre {UserId}", user.Id);
            throw new UnauthorizedException("E-posta veya şifre hatalı.");
        }

        await userManager.ResetAccessFailedCountAsync(user);
        logger.LogInformation("Giriş yapıldı {UserId}", user.Id);
        return await AuthHelper.IssueTokenAsync(userManager, tokenHandler, user);
    }
}
