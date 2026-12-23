using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Features.Favorites;
using AldinAldinAPI.Domain.Constants;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AldinAldinAPI.Api.Controllers;

/// Alıcının favori ürünleri (hesaba bağlı; web ve mobil aynı listeyi görür)
[Authorize(Roles = Roles.Buyer)]
[ApiController]
[Route("api/favorites")]
public class FavoritesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<List<ProductDto>> Get(CancellationToken ct) => await mediator.Send(new GetFavoritesQuery(), ct);

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Add(Guid productId, CancellationToken ct)
    {
        await mediator.Send(new AddFavoriteCommand(productId), ct);
        return NoContent();
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken ct)
    {
        await mediator.Send(new RemoveFavoriteCommand(productId), ct);
        return NoContent();
    }

    [HttpPost("merge")]
    public async Task<List<ProductDto>> Merge(MergeFavoritesCommand command, CancellationToken ct) => await mediator.Send(command, ct);
}
