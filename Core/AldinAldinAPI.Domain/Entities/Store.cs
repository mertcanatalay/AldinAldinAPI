using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

public class Store : BaseEntity
{
    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public string Name { get; set; } = null!;
    public string Slug { get; set; } = null!;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public string? StoreType { get; set; }          // Elektronik, Ev & Yaşam, Çoklu Kategori...
    public string? Website { get; set; }
    public string City { get; set; } = null!;

    // Şirket / fatura bilgileri
    public string? CompanyType { get; set; }        // Şahıs, Limited, Anonim
    public string? CompanyTitle { get; set; }
    public string? TaxOffice { get; set; }
    public string? TaxNumber { get; set; }
    public string? MersisNo { get; set; }
    public string? CompanyAddress { get; set; }
    public string? CompanyDistrict { get; set; }    // şirket ili = City
    public string? CompanyPostalCode { get; set; }
    public string? Iban { get; set; }
    public string? AccountHolder { get; set; }      // IBAN hesap sahibi
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? ResponseTime { get; set; }

    /// Mağazanın satıcı teklifleri (sattığı ürünler)
    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
