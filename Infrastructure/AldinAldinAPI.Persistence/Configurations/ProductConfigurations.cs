using AldinAldinAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AldinAldinAPI.Persistence.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId)
            .OnDelete(DeleteBehavior.Restrict);

        // UI'daki sabit kategoriler (sabit Id/tarih -> seed her migration'da değişmesin)
        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        b.HasData(
            Seed("7a2b1c00-0000-4000-8000-000000000001", "Elektronik", "elektronik", 1),
            Seed("7a2b1c00-0000-4000-8000-000000000002", "Ev & Yaşam", "ev-yasam", 2),
            Seed("7a2b1c00-0000-4000-8000-000000000003", "Giyim", "giyim", 3),
            Seed("7a2b1c00-0000-4000-8000-000000000004", "Aksesuar", "aksesuar", 4));

        Category Seed(string id, string name, string slug, int order) =>
            new() { Id = Guid.Parse(id), Name = name, Slug = slug, DisplayOrder = order, CreatedAt = seedDate };
    }
}

public class BrandConfiguration : IEntityTypeConfiguration<Brand>
{
    public void Configure(EntityTypeBuilder<Brand> b)
    {
        b.Property(x => x.Name).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.Slug).IsUnique();
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.Property(x => x.Name).HasMaxLength(200).IsRequired();
        b.Property(x => x.Slug).HasMaxLength(250).IsRequired();
        b.Property(x => x.Sku).HasMaxLength(50).IsRequired();
        b.Property(x => x.Rating).HasPrecision(2, 1);
        b.HasIndex(x => x.Slug).IsUnique();
        b.HasIndex(x => x.Sku).IsUnique();
        b.HasIndex(x => x.Status);

        b.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Brand).WithMany(x => x.Products).HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Store).WithMany(x => x.Products).HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t => t.HasCheckConstraint("CK_Product_Stock", "\"Stock\" >= 0"));
    }
}

public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
{
    public void Configure(EntityTypeBuilder<ProductImage> b)
    {
        b.Property(x => x.Url).HasMaxLength(500).IsRequired();
        b.HasOne(x => x.Product).WithMany(x => x.Images).HasForeignKey(x => x.ProductId);
    }
}

public class ProductColorConfiguration : IEntityTypeConfiguration<ProductColor>
{
    public void Configure(EntityTypeBuilder<ProductColor> b)
    {
        b.Property(x => x.Name).HasMaxLength(50);
        b.Property(x => x.Hex).HasMaxLength(7);
        b.HasOne(x => x.Product).WithMany(x => x.Colors).HasForeignKey(x => x.ProductId);
    }
}

public class ProductSpecificationConfiguration : IEntityTypeConfiguration<ProductSpecification>
{
    public void Configure(EntityTypeBuilder<ProductSpecification> b)
    {
        b.Property(x => x.Label).HasMaxLength(100);
        b.Property(x => x.Value).HasMaxLength(250);
        b.HasOne(x => x.Product).WithMany(x => x.Specifications).HasForeignKey(x => x.ProductId);
    }
}

public class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> b)
    {
        b.Property(x => x.Comment).HasMaxLength(2000);
        b.HasIndex(x => new { x.ProductId, x.UserId }).IsUnique();     // ürün başına 1 yorum
        b.HasOne(x => x.Product).WithMany(x => x.Reviews).HasForeignKey(x => x.ProductId);
        b.HasOne(x => x.User).WithMany(x => x.Reviews).HasForeignKey(x => x.UserId);
        b.HasOne(x => x.OrderItem).WithMany().HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.SetNull);
        b.ToTable(t => t.HasCheckConstraint("CK_Review_Rating", "\"Rating\" BETWEEN 1 AND 5"));
    }
}

public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
{
    public void Configure(EntityTypeBuilder<Favorite> b)
    {
        b.HasIndex(x => new { x.UserId, x.ProductId }).IsUnique();
        b.HasOne(x => x.User).WithMany(x => x.Favorites).HasForeignKey(x => x.UserId);
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
    }
}
