using AldinAldinAPI.Application.Features.Cart.Commands;
using AldinAldinAPI.Application.Features.Cart.Queries;
using AldinAldinAPI.Application.Features.Cart;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

/// Alıcının sunucu taraflı sepeti (Redis). Her işlem güncel sepeti döner.
[Authorize(Roles = Roles.Buyer)]
[ApiController]
[Route("api/cart")]
public class CartController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<CartDto> Get(CancellationToken ct) => await mediator.Send(new GetCartQuery(), ct);

    [HttpPost("items")]
    public async Task<CartDto> Add(AddCartItemCommand command, CancellationToken ct) => await mediator.Send(command, ct);

    [HttpPut("items")]
    public async Task<CartDto> Update(UpdateCartItemCommand command, CancellationToken ct) => await mediator.Send(command, ct);

    [HttpDelete("items/{listingId:guid}")]
    public async Task<CartDto> Remove(Guid listingId, [FromQuery] string? color, CancellationToken ct) =>
        await mediator.Send(new RemoveCartItemCommand(listingId, color), ct);

    [HttpDelete]
    public async Task<CartDto> Clear(CancellationToken ct) => await mediator.Send(new ClearCartCommand(), ct);

    [HttpPost("merge")]
    public async Task<CartDto> Merge(MergeCartCommand command, CancellationToken ct) => await mediator.Send(command, ct);
}
