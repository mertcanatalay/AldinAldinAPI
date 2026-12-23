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

namespace AldinAldinAPI.Application.Features.Stores.Commands;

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
