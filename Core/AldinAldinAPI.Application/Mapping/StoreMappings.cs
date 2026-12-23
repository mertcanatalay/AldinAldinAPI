using AldinAldinAPI.Application.DTOs;
using AldinAldinAPI.Domain.Entities;

namespace AldinAldinAPI.Application.Mapping;

public static partial class Mappings
{
    public static StoreDto ToDto(this Store s, int productCount) => new(
        s.Id, s.Name, s.Description, s.City, s.Rating, s.ReviewCount, productCount, s.CreatedAt, s.ResponseTime, s.LogoUrl);

    // Mağaza sahibine özel: şirket ve IBAN bilgileri dahil
    public static SellerStoreDto ToOwnerDto(this Store s, int productCount) => new(
        s.Id, s.Name, s.Description, s.LogoUrl, s.StoreType, s.Website, s.City, s.ResponseTime,
        s.Rating, s.ReviewCount, productCount, s.CreatedAt,
        s.CompanyType, s.CompanyTitle, s.TaxOffice, s.TaxNumber, s.MersisNo,
        s.CompanyAddress, s.CompanyDistrict, s.CompanyPostalCode, s.Iban, s.AccountHolder);
}
