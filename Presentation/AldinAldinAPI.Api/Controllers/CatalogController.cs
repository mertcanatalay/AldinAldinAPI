using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Catalog.Queries;
using AldinAldinAPI.Application.Features.Catalog;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

[ApiController]
[Route("api")]
public class CatalogController(IMediator mediator) : ControllerBase
{
    [HttpGet("categories")]
    public Task<List<CategoryDto>> GetCategories() => mediator.Send(new GetCategoriesQuery());

    [HttpGet("brands")]
    public Task<List<BrandDto>> GetBrands() => mediator.Send(new GetBrandsQuery());
}
