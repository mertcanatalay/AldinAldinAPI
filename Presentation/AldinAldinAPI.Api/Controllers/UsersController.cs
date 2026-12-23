using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Cards.Commands;
using AldinAldinAPI.Application.Features.Cards.Queries;
using AldinAldinAPI.Application.Features.Cards;
using AldinAldinAPI.Application.Features.Notifications.Commands;
using AldinAldinAPI.Application.Features.Notifications.Queries;
using AldinAldinAPI.Application.Features.Notifications;
using AldinAldinAPI.Application.Features.Users.Commands;
using AldinAldinAPI.Application.Features.Users.Queries;
using AldinAldinAPI.Application.Features.Users;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/users/me")]
public class UsersController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<UserDto> Get() => mediator.Send(new GetMeQuery());

    [HttpPut]
    public Task<UserDto> Update(UpdateMeCommand command) => mediator.Send(command);

    [HttpGet("notification-preferences")]
    public Task<NotificationPreferencesDto> GetPreferences() => mediator.Send(new GetNotificationPreferencesQuery());

    [HttpPut("notification-preferences")]
    public async Task<IActionResult> UpdatePreferences(UpdateNotificationPreferencesCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }

    [HttpGet("notifications")]
    public Task<List<NotificationDto>> GetNotifications() => mediator.Send(new GetMyNotificationsQuery());

    [HttpPost("notifications/read-all")]
    public async Task<IActionResult> ReadAllNotifications()
    {
        await mediator.Send(new MarkAllNotificationsReadCommand());
        return NoContent();
    }

    // ---- kayıtlı kartlar
    [Authorize(Roles = Roles.Buyer)]
    [HttpGet("cards")]
    public Task<List<SavedCardDto>> GetCards() => mediator.Send(new GetMyCardsQuery());

    [Authorize(Roles = Roles.Buyer)]
    [HttpPost("cards")]
    public Task<SavedCardDto> AddCard(AddCardCommand command) => mediator.Send(command);

    [Authorize(Roles = Roles.Buyer)]
    [HttpDelete("cards/{id:guid}")]
    public async Task<IActionResult> DeleteCard(Guid id)
    {
        await mediator.Send(new DeleteCardCommand(id));
        return NoContent();
    }

    // UI: PATCH { isDefault: true }
    [Authorize(Roles = Roles.Buyer)]
    [HttpPatch("cards/{id:guid}")]
    public async Task<IActionResult> SetDefaultCard(Guid id)
    {
        await mediator.Send(new SetDefaultCardCommand(id));
        return NoContent();
    }
}
