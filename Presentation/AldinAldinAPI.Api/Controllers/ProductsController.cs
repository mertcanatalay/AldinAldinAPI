using System.Text.Json;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.Exceptions;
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
    [HttpGet("{id:guid}/reviews/eligibility")]
    public Task<ReviewEligibilityDto> ReviewEligibility(Guid id) => mediator.Send(new GetReviewEligibilityQuery(id));

    [Authorize(Roles = Roles.Buyer)]
    [HttpPost("{id:guid}/reviews")]
    public Task<ReviewDto> CreateReview(Guid id, CreateReviewCommand command) =>
        mediator.Send(command with { ProductId = id });

    /// <summary>Ürün + fotoğraflar tek istekte (multipart): data = ürün JSON'ı, files = yeni fotoğraflar (en fazla 3)</summary>
    [Authorize(Roles = Roles.Seller)]
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SaveProductCommand.MaxImages * ImageFiles.MaxBytes + 256 * 1024)]
    public Task<ProductDto> Create([FromForm] ProductForm form, CancellationToken ct) => SaveAsync(form, null, ct);

    [Authorize(Roles = Roles.Seller)]
    [HttpPut("{id:guid}")]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SaveProductCommand.MaxImages * ImageFiles.MaxBytes + 256 * 1024)]
    public Task<ProductDto> Update(Guid id, [FromForm] ProductForm form, CancellationToken ct) => SaveAsync(form, id, ct);

    private async Task<ProductDto> SaveAsync(ProductForm form, Guid? id, CancellationToken ct)
    {
        SaveProductCommand? command;
        try { command = JsonSerializer.Deserialize<SaveProductCommand>(form.Data, JsonOptions); }
        catch (JsonException) { command = null; }
        if (command is null) throw new BusinessException("Ürün bilgileri okunamadı.");

        var files = form.Files ?? [];
        var streams = files.Select(f => f.OpenReadStream()).ToList();
        try
        {
            return await mediator.Send(command with
            {
                Id = id,
                NewImages = files.Select((f, i) => new NewProductImage(streams[i], f.Length)).ToList()
            }, ct);
        }
        finally
        {
            foreach (var s in streams) await s.DisposeAsync();
        }
    }

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public class ProductForm
    {
        /// <summary>SaveProductCommand JSON'ı (images: ["https://...", "new:0", ...])</summary>
        public string Data { get; set; } = "";
        public List<IFormFile>? Files { get; set; }
    }

    [Authorize(Roles = Roles.Seller)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await mediator.Send(new DeleteProductCommand(id));
        return NoContent();
    }
}
