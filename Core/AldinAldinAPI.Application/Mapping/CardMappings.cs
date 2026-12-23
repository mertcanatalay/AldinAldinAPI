using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static SavedCardDto ToDto(this SavedCard c) =>
        new(c.Id, c.Holder, c.Last4, c.Brand.ToString(), c.Expiry, c.IsDefault);
}
