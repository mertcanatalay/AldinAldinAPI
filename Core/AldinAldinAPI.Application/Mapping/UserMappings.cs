using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Entities.Identity;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static UserDto ToDto(this User u, IList<string> roles) => new(
        u.Id, u.FirstName, u.LastName, u.Email!, u.PhoneNumber ?? "",
        (roles.FirstOrDefault() ?? "Buyer").ToLowerInvariant());
}
