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

// ---- POST /addresses  &  PUT /addresses/{id}
public record SaveAddressCommand(
    string Type, string Title, string FullName, string Phone, string City, string District,
    string? PostalCode, string Line, bool IsDefault) : IRequest<AddressDto>
{
    public Guid? Id { get; init; }      // null -> yeni kayıt
}

public class SaveAddressHandler(IAddressReadRepository read, IAddressWriteRepository write, ICurrentUserService current)
    : IRequestHandler<SaveAddressCommand, AddressDto>
{
    public async Task<AddressDto> Handle(SaveAddressCommand r, CancellationToken ct)
    {
        var userId = current.RequiredUserId;
        var all = await read.GetWhere(a => a.UserId == userId).ToListAsync(ct);

        Address address;
        if (r.Id is null)
        {
            address = new Address { UserId = userId };
            await write.AddAsync(address, ct);
        }
        else
        {
            address = all.FirstOrDefault(a => a.Id == r.Id) ?? throw new NotFoundException("Adres bulunamadı.");
        }

        address.Type = EnumText.ToAddressType(r.Type);
        address.Title = r.Title.Trim();
        address.FullName = r.FullName.Trim();
        address.Phone = r.Phone.Trim();
        address.City = r.City.Trim();
        address.District = r.District.Trim();
        address.PostalCode = r.PostalCode;
        address.Line = r.Line.Trim();

        // ilk adres otomatik varsayılan; tek bir varsayılan olabilir
        address.IsDefault = r.IsDefault || all.Count(a => a.Id != address.Id) == 0;
        if (address.IsDefault)
            foreach (var other in all.Where(a => a.Id != address.Id)) other.IsDefault = false;

        await write.SaveAsync(ct);
        return address.ToDto();
    }
}
