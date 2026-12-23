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

// ---- DELETE /users/me/cards/{id}
public record DeleteCardCommand(Guid Id) : IRequest;

public class DeleteCardHandler(ISavedCardReadRepository read, ISavedCardWriteRepository write, ICurrentUserService current)
    : IRequestHandler<DeleteCardCommand>
{
    public async Task Handle(DeleteCardCommand r, CancellationToken ct)
    {
        var card = await read.GetSingleAsync(c => c.Id == r.Id && c.UserId == current.RequiredUserId, true, ct)
                   ?? throw new NotFoundException("Kart bulunamadı.");
        write.Remove(card);
        await write.SaveAsync(ct);
    }
}
