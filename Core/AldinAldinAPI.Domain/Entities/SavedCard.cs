using AldinAldinAPI.Domain.Entities.Common;
using AldinAldinAPI.Domain.Entities.Identity;
using AldinAldinAPI.Domain.Enums;

namespace AldinAldinAPI.Domain.Entities;

// Kart numarası ASLA saklanmaz; sadece ödeme sağlayıcının token'ı tutulur.
public class SavedCard : BaseEntity
{
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public string Holder { get; set; } = null!;
    public string Last4 { get; set; } = null!;
    public CardBrand Brand { get; set; }
    public string Expiry { get; set; } = null!;     // MM/YY
    public string ProviderToken { get; set; } = null!;
    public bool IsDefault { get; set; }
}
