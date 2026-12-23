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

// ---- GET /seller/store
public record GetMyStoreQuery : IRequest<SellerStoreDto>;

public class GetMyStoreHandler(IStoreReadRepository read, IListingReadRepository listingRead, ICurrentUserService current)
    : IRequestHandler<GetMyStoreQuery, SellerStoreDto>
{
    public async Task<SellerStoreDto> Handle(GetMyStoreQuery r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var count = await listingRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }
}
