using AldinAldinAPI.Application.Common;
using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static AddressDto ToDto(this Address a) => new(
        a.Id, a.Type.ToText(), a.Title, a.FullName, a.Phone, a.City, a.District, a.PostalCode, a.Line, a.IsDefault);
}
