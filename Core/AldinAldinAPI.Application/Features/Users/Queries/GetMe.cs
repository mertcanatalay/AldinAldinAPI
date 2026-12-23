using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Users.Queries;

// ---- GET /users/me
public record GetMeQuery : IRequest<UserDto>;

public class GetMeHandler(UserManager<User> userManager, ICurrentUserService current) : IRequestHandler<GetMeQuery, UserDto>
{
    public async Task<UserDto> Handle(GetMeQuery r, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(current.RequiredUserId.ToString())
                   ?? throw new UnauthorizedException();
        return user.ToDto(await userManager.GetRolesAsync(user));
    }
}
