using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Products;
using AldinAldinAPI.Application.Features.Stores;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api/stores")]
public class StoresController(IMediator mediator) : ControllerBase
{
    [HttpGet("{id:guid}")]
    public Task<StoreDto> GetById(Guid id) => mediator.Send(new GetStoreByIdQuery(id));

    [HttpGet("{id:guid}/products")]
    public Task<List<ProductDto>> GetProducts(Guid id) => mediator.Send(new GetProductsQuery(StoreId: id));
}
