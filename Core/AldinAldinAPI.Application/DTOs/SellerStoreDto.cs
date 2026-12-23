namespace AldinAldinAPI.Application.DTOs;

// Sadece mağaza sahibine (GET/PUT /seller/store): vitrin + şirket + ödeme bilgileri
public record SellerStoreDto(
    Guid Id, string Name, string? Description, string? LogoUrl, string? StoreType, string? Website, string City, string? ResponseTime,
    decimal Rating, int ReviewCount, int ProductCount, DateTime JoinedAt,
    string? CompanyType, string? CompanyTitle, string? TaxOffice, string? TaxNumber, string? MersisNo,
    string? CompanyAddress, string? CompanyDistrict, string? CompanyPostalCode, string? Iban, string? AccountHolder);
