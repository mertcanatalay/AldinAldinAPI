using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Application.Features.Users.Commands;

// ---- PUT /users/me  (e-posta değişikliği ayrı, doğrulamalı bir akış olmalı; burada değiştirilmez)
public record UpdateMeCommand(string? FirstName, string? LastName, string? Phone) : IRequest<UserDto>;

public class UpdateMeHandler(UserManager<User> userManager, ICurrentUserService current) : IRequestHandler<UpdateMeCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateMeCommand r, CancellationToken ct)
    {
        var user = await userManager.FindByIdAsync(current.RequiredUserId.ToString())
                   ?? throw new UnauthorizedException();

        if (!string.IsNullOrWhiteSpace(r.FirstName)) user.FirstName = r.FirstName.Trim();
        if (!string.IsNullOrWhiteSpace(r.LastName)) user.LastName = r.LastName.Trim();
        if (r.Phone is not null) user.PhoneNumber = r.Phone.Trim();

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded) throw new BusinessException(string.Join(" ", result.Errors.Select(e => e.Description)));
        return user.ToDto(await userManager.GetRolesAsync(user));
    }
}
