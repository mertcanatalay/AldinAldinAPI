using AldinAldinAPI.Domain.Constants;
using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AldinAldinAPI.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> b)
    {
        b.Property(x => x.FirstName).HasMaxLength(50).IsRequired();
        b.Property(x => x.LastName).HasMaxLength(50).IsRequired();
        b.Property(x => x.PhoneNumber).HasMaxLength(20);
        b.Property(x => x.RefreshToken).HasMaxLength(500);
        // Email / UserName uzunluk ve index'leri Identity tarafından ayarlanır;
        // e-posta tekilliği ServiceRegistration'daki RequireUniqueEmail ile sağlanır.

        b.HasOne(x => x.Store).WithOne(x => x.Owner).HasForeignKey<Store>(x => x.OwnerId);
        b.HasOne(x => x.Cart).WithOne(x => x.User).HasForeignKey<Cart>(x => x.UserId);
        b.HasOne(x => x.NotificationPreference).WithOne(x => x.User)
            .HasForeignKey<NotificationPreference>(x => x.UserId);
    }
}

public class AppRoleConfiguration : IEntityTypeConfiguration<AppRole>
{
    // Sabit Id ve ConcurrencyStamp -> her migration'da seed tekrar değişmesin
    public void Configure(EntityTypeBuilder<AppRole> b)
    {
        b.HasData(
            Role("6f1c2a5e-0000-4000-8000-000000000001", Roles.Buyer),
            Role("6f1c2a5e-0000-4000-8000-000000000002", Roles.Seller),
            Role("6f1c2a5e-0000-4000-8000-000000000003", Roles.Admin));
    }

    private static AppRole Role(string id, string name) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        NormalizedName = name.ToUpperInvariant(),
        ConcurrencyStamp = id
    };
}

public class StoreConfiguration : IEntityTypeConfiguration<Store>
{
    public void Configure(EntityTypeBuilder<Store> b)
    {
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(120).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.Property(x => x.Rating).HasPrecision(2, 1);
        b.Property(x => x.StoreType).HasMaxLength(50);
        b.Property(x => x.Website).HasMaxLength(200);
        b.Property(x => x.CompanyType).HasMaxLength(20);
        b.Property(x => x.CompanyTitle).HasMaxLength(200);
        b.Property(x => x.TaxOffice).HasMaxLength(100);
        b.Property(x => x.TaxNumber).HasMaxLength(11);
        b.Property(x => x.MersisNo).HasMaxLength(16);
        b.Property(x => x.CompanyAddress).HasMaxLength(500);
        b.Property(x => x.CompanyDistrict).HasMaxLength(50);
        b.Property(x => x.CompanyPostalCode).HasMaxLength(5);
        b.Property(x => x.Iban).HasMaxLength(34);
        b.Property(x => x.AccountHolder).HasMaxLength(200);
    }
}

public class AddressConfiguration : IEntityTypeConfiguration<Address>
{
    public void Configure(EntityTypeBuilder<Address> b)
    {
        b.Property(x => x.Title).HasMaxLength(50);
        b.Property(x => x.FullName).HasMaxLength(100);
        b.Property(x => x.Phone).HasMaxLength(20);
        b.Property(x => x.City).HasMaxLength(50);
        b.Property(x => x.District).HasMaxLength(50);
        b.Property(x => x.PostalCode).HasMaxLength(10);
        b.Property(x => x.Line).HasMaxLength(500);
        b.HasOne(x => x.User).WithMany(x => x.Addresses).HasForeignKey(x => x.UserId);
    }
}

public class SavedCardConfiguration : IEntityTypeConfiguration<SavedCard>
{
    public void Configure(EntityTypeBuilder<SavedCard> b)
    {
        b.Property(x => x.Last4).HasMaxLength(4).IsFixedLength();
        b.Property(x => x.Expiry).HasMaxLength(5);
        b.HasOne(x => x.User).WithMany(x => x.SavedCards).HasForeignKey(x => x.UserId);
    }
}

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> b)
    {
        b.Property(x => x.Title).HasMaxLength(150);
        b.HasIndex(x => new { x.UserId, x.IsRead });
        b.HasOne(x => x.User).WithMany(x => x.Notifications).HasForeignKey(x => x.UserId);
    }
}

public class SupportTicketConfiguration : IEntityTypeConfiguration<SupportTicket>
{
    public void Configure(EntityTypeBuilder<SupportTicket> b)
    {
        b.Property(x => x.Email).HasMaxLength(150);
        b.Property(x => x.Subject).HasMaxLength(200);
        b.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.SetNull);
    }
}
