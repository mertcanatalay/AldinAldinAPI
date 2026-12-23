using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Addresses.Commands;

// ---- DELETE /addresses/{id}
public record DeleteAddressCommand(Guid Id) : IRequest;

public class DeleteAddressHandler(IAddressReadRepository read, IAddressWriteRepository write, ICurrentUserService current)
    : IRequestHandler<DeleteAddressCommand>
{
    public async Task Handle(DeleteAddressCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var address = await read.GetSingleAsync(a => a.Id == r.Id && a.UserId == userId, true, ct)
                      ?? throw new NotFoundException("Adres bulunamadı.");
        write.Remove(address);

        if (address.IsDefault)   // varsayılan silindiyse en eski adresi varsayılan yap
        {
            var next = await read.GetWhere(a => a.UserId == userId && a.Id != r.Id).OrderBy(a => a.CreatedAt)
                .FirstOrDefaultAsync(ct);
            if (next is not null) next.IsDefault = true;
        }
        await write.SaveAsync(ct);
    }
}
