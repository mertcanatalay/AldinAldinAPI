using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Auth.Commands;

public record LoginCommand(string Email, string Password) : IRequest<AuthResponse>;

public class LoginHandler(UserManager<User> userManager, ITokenHandler tokenHandler)
    : IRequestHandler<LoginCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(LoginCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByEmailAsync(r.Email.Trim())
                   ?? throw new UnauthorizedException("E-posta veya şifre hatalı.");

        if (await userManager.IsLockedOutAsync(user))
            throw new UnauthorizedException("Çok fazla hatalı deneme. Lütfen 15 dakika sonra tekrar deneyin.");

        if (!await userManager.CheckPasswordAsync(user, r.Password))
        {
            await userManager.AccessFailedAsync(user);      // 5 hatada kilitlenir
            throw new UnauthorizedException("E-posta veya şifre hatalı.");
        }

        await userManager.ResetAccessFailedCountAsync(user);
        return await AuthHelper.IssueTokenAsync(userManager, tokenHandler, user);
    }
}
