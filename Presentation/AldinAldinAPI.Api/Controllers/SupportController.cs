using AldinAldinAPI.Application.Features.Support.Commands;
using AldinAldinAPI.Application.Features.Support;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/support")]
public class SupportController(IMediator mediator) : ControllerBase
{
    [HttpPost("messages")]
    public async Task<IActionResult> Send(CreateSupportMessageCommand command)
    {
        await mediator.Send(command);
        return NoContent();
    }
}
