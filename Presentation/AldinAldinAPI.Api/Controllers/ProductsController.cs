using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Products;
using AldinAldinAPI.Application.Features.Reviews;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<List<ProductDto>> GetAll([FromQuery] string? category, [FromQuery] string? search) =>
        mediator.Send(new GetProductsQuery(category, search));

    [HttpGet("{id:guid}")]
    public Task<ProductDto> GetById(Guid id) => mediator.Send(new GetProductByIdQuery(id));

    [HttpGet("{id:guid}/reviews")]
    public Task<List<ReviewDto>> GetReviews(Guid id) => mediator.Send(new GetProductReviewsQuery(id));

    [Authorize(Roles = Roles.Buyer)]
    [HttpPost("{id:guid}/reviews")]
    public Task<ReviewDto> CreateReview(Guid id, CreateReviewCommand command) =>
        mediator.Send(command with { ProductId = id });

    [Authorize(Roles = Roles.Seller)]
    [HttpPost]
    public Task<ProductDto> Create(SaveProductCommand command) => mediator.Send(command with { Id = null });

    [Authorize(Roles = Roles.Seller)]
    [HttpPut("{id:guid}")]
    public Task<ProductDto> Update(Guid id, SaveProductCommand command) => mediator.Send(command with { Id = id });

    [Authorize(Roles = Roles.Seller)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }
}
