using AldinAldinAPI.Application.Abstractions.Services;
using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Application.Exceptions;
using AldinAldinAPI.Application.Mapping;
using AldinAldinAPI.Application.Repositories;
using AldinAldinAPI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AldinAldinAPI.Application.Features.Stores;

// ---- GET /stores/{id}
public record GetStoreByIdQuery(Guid Id) : IRequest<StoreDto>;

public class GetStoreByIdHandler(IStoreReadRepository read, IProductReadRepository productRead)
    : IRequestHandler<GetStoreByIdQuery, StoreDto>
{
    public async Task<StoreDto> Handle(GetStoreByIdQuery r, CancellationToken ct)
    {
        var store = await read.GetByIdAsync(r.Id, false, ct) ?? throw new NotFoundException("Mağaza bulunamadı.");
        var count = await productRead.GetWhere(p => p.StoreId == r.Id && p.Status == ProductStatus.Published, false).CountAsync(ct);
        return store.ToDto(count);
    }
}

// ---- GET /seller/store
public record GetMyStoreQuery : IRequest<StoreDto>;

public class GetMyStoreHandler(IStoreReadRepository read, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<GetMyStoreQuery, StoreDto>
{
    public async Task<StoreDto> Handle(GetMyStoreQuery r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, ct: ct);
        var count = await productRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }
}

// ---- PUT /seller/store
public record UpdateMyStoreCommand(string Name, string? Description, string City, string? ResponseTime, string? Iban)
    : IRequest<StoreDto>;

public class UpdateMyStoreHandler(
    IStoreReadRepository read, IStoreWriteRepository write, IProductReadRepository productRead, ICurrentUserService current)
    : IRequestHandler<UpdateMyStoreCommand, StoreDto>
{
    public async Task<StoreDto> Handle(UpdateMyStoreCommand r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        store.Name = r.Name.Trim();
        store.Description = r.Description;
        store.City = r.City.Trim();
        store.ResponseTime = r.ResponseTime;
        store.Iban = string.IsNullOrWhiteSpace(r.Iban) ? null : r.Iban.Replace(" ", "").ToUpperInvariant();
        await write.SaveAsync(ct);

        var count = await productRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }
}
