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

namespace AldinAldinAPI.Application.Features.Stores;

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

// ---- PUT /seller/store
public record UpdateMyStoreCommand(
    string Name, string? Description, string? StoreType, string? Website, string City, string? ResponseTime,
    string? CompanyType, string? CompanyTitle, string? TaxOffice, string? TaxNumber, string? MersisNo,
    string? CompanyAddress, string? CompanyDistrict, string? CompanyPostalCode, string? Iban, string? AccountHolder)
    : IRequest<SellerStoreDto>;

public class UpdateMyStoreHandler(
    IStoreReadRepository read, IStoreWriteRepository write, IListingReadRepository listingRead, ICurrentUserService current)
    : IRequestHandler<UpdateMyStoreCommand, SellerStoreDto>
{
    public async Task<SellerStoreDto> Handle(UpdateMyStoreCommand r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        store.Name = r.Name.Trim();
        store.Description = Clean(r.Description);
        store.StoreType = Clean(r.StoreType);
        store.Website = Clean(r.Website);
        store.City = r.City.Trim();
        store.ResponseTime = Clean(r.ResponseTime);
        store.CompanyType = Clean(r.CompanyType);
        store.CompanyTitle = Clean(r.CompanyTitle);
        store.TaxOffice = Clean(r.TaxOffice);
        store.TaxNumber = Clean(r.TaxNumber);
        store.MersisNo = Clean(r.MersisNo);
        store.CompanyAddress = Clean(r.CompanyAddress);
        store.CompanyDistrict = Clean(r.CompanyDistrict);
        store.CompanyPostalCode = Clean(r.CompanyPostalCode);
        store.Iban = string.IsNullOrWhiteSpace(r.Iban) ? null : r.Iban.Replace(" ", "").ToUpperInvariant();
        store.AccountHolder = Clean(r.AccountHolder);
        await write.SaveAsync(ct);

        var count = await listingRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }

    private static string? Clean(string? v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();
}

// ---- PUT /seller/store/logo   (önce POST /files ile yüklenir, dönen url buraya verilir; null = logoyu kaldır)
public record UpdateMyStoreLogoCommand(string? LogoUrl) : IRequest<SellerStoreDto>;

public class UpdateMyStoreLogoHandler(
    IStoreReadRepository read, IStoreWriteRepository write, IListingReadRepository listingRead,
    ICurrentUserService current, IFileStorage storage) : IRequestHandler<UpdateMyStoreLogoCommand, SellerStoreDto>
{
    public async Task<SellerStoreDto> Handle(UpdateMyStoreLogoCommand r, CancellationToken ct)
    {
        var store = await read.GetByOwnerAsync(current.RequiredUserId, tracking: true, ct: ct);
        var oldUrl = store.LogoUrl;
        store.LogoUrl = string.IsNullOrWhiteSpace(r.LogoUrl) ? null : r.LogoUrl.Trim();
        await write.SaveAsync(ct);

        // eski logo kaydedildikten sonra depodan silinir (başka depoya / hazır görsele aitse dokunulmaz)
        if (oldUrl is not null && oldUrl != store.LogoUrl && storage.IsOwnUrl(oldUrl))
            await storage.DeleteAsync(oldUrl, ct);

        var count = await listingRead.GetWhere(p => p.StoreId == store.Id, false).CountAsync(ct);
        return store.ToOwnerDto(count);
    }
}
