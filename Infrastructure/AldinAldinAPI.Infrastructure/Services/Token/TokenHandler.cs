using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AldinAldinAPI.Application.Abstractions.Token;
using AldinAldinAPI.Domain.Entities.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace AldinAldinAPI.Infrastructure.Services.Token;

public class TokenHandler(IOptions<TokenOptions> options) : ITokenHandler
{
    private readonly TokenOptions _o = options.Value;

    public TokenDto CreateToken(User user, IList<string> roles)
    {
        var expiration = DateTime.UtcNow.AddMinutes(_o.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Email, user.Email!),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var accessToken = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = _o.Issuer,
            Audience = _o.Audience,
            Subject = new ClaimsIdentity(claims),
            NotBefore = DateTime.UtcNow,
            Expires = expiration,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_o.SecurityKey)), SecurityAlgorithms.HmacSha256)
        });

        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        return new TokenDto(accessToken, expiration, refreshToken, DateTime.UtcNow.AddDays(_o.RefreshTokenDays));
    }
}
