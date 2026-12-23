namespace AldinAldinAPI.Application.DTOs;

public record AddressDto(
    Guid Id, string Type, string Title, string FullName, string Phone, string City, string District,
    string? PostalCode, string Line, bool IsDefault);
