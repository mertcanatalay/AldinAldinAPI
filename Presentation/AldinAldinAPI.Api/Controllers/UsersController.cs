using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Cards;
using AldinAldinAPI.Application.Features.Notifications;
using AldinAldinAPI.Application.Features.Users;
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
    [HttpGet("cards")]
    public Task<List<SavedCardDto>> GetCards() => mediator.Send(new GetMyCardsQuery());

    [HttpPost("cards")]
    public Task<SavedCardDto> AddCard(AddCardCommand command) => mediator.Send(command);

    [HttpDelete("cards/{id:guid}")]
    public async Task<IActionResult> DeleteCard(Guid id)
    {
        await mediator.Send(new DeleteCardCommand(id));
        return NoContent();
    }

    // UI: PATCH { isDefault: true }
    [HttpPatch("cards/{id:guid}")]
    public async Task<IActionResult> SetDefaultCard(Guid id)
    {
        await mediator.Send(new SetDefaultCardCommand(id));
        return NoContent();
    }
}
