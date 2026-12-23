using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Addresses.Commands;
using AldinAldinAPI.Application.Features.Addresses.Queries;
using AldinAldinAPI.Application.Features.Addresses;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Buyer)]
[Route("api/addresses")]
public class AddressesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<List<AddressDto>> GetAll() => mediator.Send(new GetMyAddressesQuery());

    [HttpPost]
    public Task<AddressDto> Create(SaveAddressCommand command) => mediator.Send(command with { Id = null });

    [HttpPut("{id:guid}")]
    public Task<AddressDto> Update(Guid id, SaveAddressCommand command) => mediator.Send(command with { Id = id });

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteAddressCommand(id));
        return NoContent();
    }
}
