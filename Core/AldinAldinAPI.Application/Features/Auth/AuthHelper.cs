using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Auth;

internal static class AuthHelper
{
    /// Access + refresh token üretir, refresh token'ı kullanıcıya kaydeder.
    public static async Task<AuthResponse> IssueTokenAsync(UserManager<User> userManager, ITokenHandler tokenHandler, User user)
    {
        var roles = await userManager.GetRolesAsync(user);
        var token = tokenHandler.CreateToken(user, roles);

        user.RefreshToken = token.RefreshToken;
        user.RefreshTokenExpiresAt = token.RefreshTokenExpiration;
        await userManager.UpdateAsync(user);

        return new AuthResponse(token.AccessToken, token.Expiration, token.RefreshToken, user.ToDto(roles));
    }

    public static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new BusinessException(string.Join(" ", result.Errors.Select(e => e.Description)));
    }
}
