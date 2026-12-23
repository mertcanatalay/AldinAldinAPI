using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Returns.Commands;
using AldinAldinAPI.Application.Features.Returns.Queries;
using AldinAldinAPI.Application.Features.Returns;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Buyer)]
[Route("api/returns")]
public class ReturnsController(IMediator mediator) : ControllerBase
{
    /// Sayfalı; orderNo: yalnızca o siparişin talepleri
    [HttpGet("me")]
    public Task<PagedResult<ReturnRequestDto>> GetMine([FromQuery] string? orderNo, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        mediator.Send(new GetMyReturnsQuery(orderNo, page, pageSize));

    [HttpPost]
    public Task<ReturnRequestDto> Create(CreateReturnCommand command) => mediator.Send(command);
}
