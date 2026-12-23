using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static CategoryDto ToDto(this Category c) => new(c.Id, c.Name, c.Slug, c.ParentId);
    public static BrandDto ToDto(this Brand b) => new(b.Id, b.Name, b.Slug);
}
