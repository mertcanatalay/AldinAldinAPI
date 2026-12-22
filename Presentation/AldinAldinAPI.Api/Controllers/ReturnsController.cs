using AldinAldinAPI.Domain.Constants;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Returns;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Buyer)]
[Route("api/returns")]
public class ReturnsController(IMediator mediator) : ControllerBase
{
    [HttpGet("me")]
    public Task<List<ReturnRequestDto>> GetMine() => mediator.Send(new GetMyReturnsQuery());

    [HttpPost]
    public Task<ReturnRequestDto> Create(CreateReturnCommand command) => mediator.Send(command);
}
