namespace AldinAldinAPI.Application.DTOs;

public record StoreDto(
    Guid Id, string Name, string? Description, string City, decimal Rating, int ReviewCount, int ProductCount,
    DateTime JoinedAt, string? ResponseTime, string? LogoUrl);
