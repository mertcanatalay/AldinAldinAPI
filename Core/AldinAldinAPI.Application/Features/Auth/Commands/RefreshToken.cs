using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Domain.Entities.Identity;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;

public class RefreshTokenHandler(UserManager<User> userManager, ITokenHandler tokenHandler)
    : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    public async Task<AuthResponse> Handle(RefreshTokenCommand r, CancellationToken ct)
    {
        var user = await userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == r.RefreshToken, ct);
        if (user is null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
            throw new UnauthorizedException("Oturumun süresi doldu, lütfen tekrar giriş yapın.");

        return await AuthHelper.IssueTokenAsync(userManager, tokenHandler, user);
    }
}
