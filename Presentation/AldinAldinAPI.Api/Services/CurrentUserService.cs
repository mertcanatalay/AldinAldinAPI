using System.Security.Claims;
using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Exceptions;

namespace AldinAldinAPI.Api.Services;

public class CurrentUserService(IHttpContextAccessor accessor) : ICurrentUserService
{
    public Guid? UserId =>
        Guid.TryParse(accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : null;

    public Guid RequiredUserId => UserId ?? throw new UnauthorizedException();
}
