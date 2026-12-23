using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Favorites.Queries;

// ---- GET /favorites/ids  (ürün kartlarındaki kalp: tüm favori ürün Id'leri, hafif)
public record GetFavoriteIdsQuery : IRequest<List<Guid>>;

public class GetFavoriteIdsHandler(IFavoriteReadRepository favRead, ICurrentUserService current) : IRequestHandler<GetFavoriteIdsQuery, List<Guid>>
{
    public Task<List<Guid>> Handle(GetFavoriteIdsQuery r, CancellationToken ct) =>
        FavoriteList.IdsAsync(favRead, current.RequiredUserId, ct);
}
