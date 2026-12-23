namespace AldinAldinAPI.Application.DTOs;

public record SavedCardDto(Guid Id, string Holder, string Last4, string Brand, string Expiry, bool IsDefault);
