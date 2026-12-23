using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Cards.Commands;

// ---- PATCH /users/me/cards/{id}  { isDefault: true }
public record SetDefaultCardCommand(Guid Id) : IRequest;

public class SetDefaultCardHandler(ISavedCardReadRepository read, ISavedCardWriteRepository write, ICurrentUserService current)
    : IRequestHandler<SetDefaultCardCommand>
{
    public async Task Handle(SetDefaultCardCommand r, CancellationToken ct)
    {
        var cards = await read.GetWhere(c => c.UserId == current.RequiredUserId).ToListAsync(ct);
        if (cards.All(c => c.Id != r.Id)) throw new NotFoundException("Kart bulunamadı.");
        cards.ForEach(c => c.IsDefault = c.Id == r.Id);
        await write.SaveAsync(ct);
    }
}
