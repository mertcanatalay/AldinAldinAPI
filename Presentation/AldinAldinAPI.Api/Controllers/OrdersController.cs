using AldinAldinAPI.Domain.Constants;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Orders;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Buyer)]
[Route("api/orders")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    [HttpGet("me")]
    public Task<List<OrderDto>> GetMine() => mediator.Send(new GetMyOrdersQuery());

    [HttpGet("{orderNo}")]
    public Task<OrderDto> GetByNo(string orderNo) => mediator.Send(new GetOrderByNoQuery(orderNo));

    [HttpPost]
    public Task<CreateOrderResult> Create(CreateOrderCommand command) => mediator.Send(command);

    [HttpPost("{orderNo}/cancel")]
    public async Task<IActionResult> Cancel(string orderNo)
    {
        await mediator.Send(new CancelOrderCommand(orderNo));
        return NoContent();
    }
}
