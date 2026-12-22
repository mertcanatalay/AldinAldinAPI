using AldinAldinAPI.Domain.Entities.Identity;

namespace AldinAldinAPI.Application.Abstractions.Token;

public record TokenDto(string AccessToken, DateTime Expiration, string RefreshToken, DateTime RefreshTokenExpiration);

public interface ITokenHandler
{
    TokenDto CreateToken(User user, IList<string> roles);
}
