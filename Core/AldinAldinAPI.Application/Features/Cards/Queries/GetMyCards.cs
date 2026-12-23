using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Cards.Queries;

// ---- GET /users/me/cards
public record GetMyCardsQuery : IRequest<List<SavedCardDto>>;

public class GetMyCardsHandler(ISavedCardReadRepository read, ICurrentUserService current)
    : IRequestHandler<GetMyCardsQuery, List<SavedCardDto>>
{
    public async Task<List<SavedCardDto>> Handle(GetMyCardsQuery r, CancellationToken ct)
    {
        var cards = await read.GetWhere(c => c.UserId == current.RequiredUserId, false)
            .OrderByDescending(c => c.IsDefault).ThenByDescending(c => c.CreatedAt).ToListAsync(ct);
        return cards.Select(c => c.ToDto()).ToList();
    }
}
