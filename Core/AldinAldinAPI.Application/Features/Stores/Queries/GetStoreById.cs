using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Abstractions.Storage;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Stores.Queries;

// ---- GET /stores/{id}
public record GetStoreByIdQuery(Guid Id) : IRequest<StoreDto>;

public class GetStoreByIdHandler(IStoreReadRepository read, IListingReadRepository listingRead)
    : IRequestHandler<GetStoreByIdQuery, StoreDto>
{
    public async Task<StoreDto> Handle(GetStoreByIdQuery r, CancellationToken ct)
    {
        var store = await read.GetByIdAsync(r.Id, false, ct) ?? throw new NotFoundException("Mağaza bulunamadı.");
        var count = await listingRead.GetWhere(p => p.StoreId == r.Id && p.Status == ProductStatus.Published, false).CountAsync(ct);
        return store.ToDto(count);
    }
}
