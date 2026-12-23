using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Orders.Commands;
using AldinAldinAPI.Application.Features.Orders.Queries;
using AldinAldinAPI.Application.Features.Orders;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Buyer)]
[Route("api/orders")]
public class OrdersController(IMediator mediator) : ControllerBase
{
    /// Sayfalı; status: durum metni ya da "Devam Eden". counts: durum sayıları
    [HttpGet("me")]
    public Task<PagedResult<OrderDto>> GetMine([FromQuery] string? status, [FromQuery] int page = 1, [FromQuery] int pageSize = 10) =>
        mediator.Send(new GetMyOrdersQuery(status, page, pageSize));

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
