using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Products.Queries;
using AldinAldinAPI.Application.Features.Products;
using AldinAldinAPI.Application.Features.Stores.Queries;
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

    /// Sayfalı; sort: priceAsc | priceDesc | mostReviewed (varsayılan: mağazaya en son eklenen). counts: kategori sayıları
    [HttpGet("{id:guid}/products")]
    public Task<PagedResult<ProductDto>> GetProducts(Guid id, [FromQuery] string? category, [FromQuery] string? search, [FromQuery] string? sort,
        [FromQuery] int page = 1, [FromQuery] int pageSize = CatalogPaging.DefaultPageSize) =>
        mediator.Send(new GetStoreProductsQuery(id, category, search, sort, page, pageSize));
}
