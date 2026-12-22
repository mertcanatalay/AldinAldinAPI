namespace AldinAldinAPI.Application.Abstractions.Services;

public interface ICurrentUserService
{
    Guid? UserId { get; }

    /// Giriş yapılmamışsa UnauthorizedException fırlatır.
    Guid RequiredUserId { get; }
}
