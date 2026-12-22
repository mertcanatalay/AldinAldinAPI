using AldinAldinAPI.Domain.Entities.Common;
using Microsoft.AspNetCore.Identity;

namespace AldinAldinAPI.Domain.Entities.Identity;

// Email, UserName, PhoneNumber, PasswordHash, EmailConfirmed, Lockout... IdentityUser'dan gelir.
// Rol (Buyer / Seller / Admin) AspNetUserRoles tablosunda tutulur.
public class User : IdentityUser<Guid>, IAuditableEntity
{
    public User() => Id = Guid.NewGuid();

    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;

    // JWT yenileme için
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }

    public Store? Store { get; set; }                       // sadece satıcılar
    public Cart? Cart { get; set; }
    public NotificationPreference? NotificationPreference { get; set; }
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<SavedCard> SavedCards { get; set; } = new List<SavedCard>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    public ICollection<ReturnRequest> ReturnRequests { get; set; } = new List<ReturnRequest>();
}
