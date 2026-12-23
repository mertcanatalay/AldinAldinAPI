namespace AldinAldinAPI.Application.DTOs;

public record CategoryDto(Guid Id, string Name, string Slug, Guid? ParentId);
