using AldinAldinAPI.Domain.Entities;
using AldinAldinAPI.Persistence.Seeds;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AldinAldinAPI.Persistence.Configurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> b)
    {
        b.Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.HasIndex(x => x.PlateCode).IsUnique();
        b.HasIndex(x => x.Name).IsUnique();
        b.HasData(LocationSeed.Cities);
    }
}

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> b)
    {
        b.Property(x => x.Name).HasMaxLength(50).IsRequired();
        b.HasIndex(x => new { x.CityId, x.Name }).IsUnique();
        b.HasOne(x => x.City).WithMany(c => c.Districts).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
        b.HasData(LocationSeed.Districts);
    }
}
