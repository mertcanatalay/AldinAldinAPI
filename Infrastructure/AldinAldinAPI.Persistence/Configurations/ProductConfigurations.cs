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

        b.HasIndex(x => x.Name).IsUnique();   // ürün/mağaza türü kategoriye adıyla bağlanır
        b.HasData(Seeds.CategorySeed.All);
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
        b.Property(x => x.Barcode).HasMaxLength(50);
        b.Property(x => x.Rating).HasPrecision(2, 1);
        b.HasIndex(x => x.Slug).IsUnique();
        // aynı barkodla ikinci katalog ürünü açılamaz (silinmiş ürünler hariç)
        b.HasIndex(x => x.Barcode).IsUnique().HasFilter("\"Barcode\" IS NOT NULL AND \"IsDeleted\" = false");

        b.HasOne(x => x.Category).WithMany(x => x.Products).HasForeignKey(x => x.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Brand).WithMany(x => x.Products).HasForeignKey(x => x.BrandId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.OwnerStore).WithMany().HasForeignKey(x => x.OwnerStoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ListingConfiguration : IEntityTypeConfiguration<Listing>
{
    public void Configure(EntityTypeBuilder<Listing> b)
    {
        b.Property(x => x.Sku).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.Status);
        // mağaza başına ürün için tek teklif, SKU mağaza içinde benzersiz (silinmiş teklifler hariç)
        b.HasIndex(x => new { x.ProductId, x.StoreId }).IsUnique().HasFilter("\"IsDeleted\" = false");
        b.HasIndex(x => new { x.StoreId, x.Sku }).IsUnique().HasFilter("\"IsDeleted\" = false");

        b.HasOne(x => x.Product).WithMany(x => x.Listings).HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Store).WithMany(x => x.Listings).HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);

        b.ToTable(t => t.HasCheckConstraint("CK_Listing_Stock", "\"Stock\" >= 0"));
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
