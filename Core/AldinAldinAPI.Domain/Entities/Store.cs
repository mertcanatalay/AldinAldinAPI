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
    public string City { get; set; } = null!;
    public string? TaxNumber { get; set; }
    public string? Iban { get; set; }
    public decimal Rating { get; set; }
    public int ReviewCount { get; set; }
    public string? ResponseTime { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}
