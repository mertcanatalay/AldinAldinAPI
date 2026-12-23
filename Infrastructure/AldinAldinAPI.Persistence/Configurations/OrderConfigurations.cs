using AldinAldinAPI.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AldinAldinAPI.Persistence.Configurations;

public class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> b)
    {
        b.Property(x => x.Color).HasMaxLength(50);
        b.HasOne(x => x.Cart).WithMany(x => x.Items).HasForeignKey(x => x.CartId);
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
    }
}

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> b)
    {
        b.Property(x => x.OrderNo).HasMaxLength(30).IsRequired();
        b.HasIndex(x => x.OrderNo).IsUnique();
        b.HasIndex(x => new { x.UserId, x.CreatedAt });
        b.Property(x => x.ShippingFullName).HasMaxLength(100);
        b.Property(x => x.ShippingPhone).HasMaxLength(20);
        b.Property(x => x.ShippingCity).HasMaxLength(50);
        b.Property(x => x.ShippingDistrict).HasMaxLength(50);
        b.Property(x => x.ShippingPostalCode).HasMaxLength(10);
        b.Property(x => x.ShippingLine).HasMaxLength(500);

        b.HasOne(x => x.User).WithMany(x => x.Orders).HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Payment).WithOne(x => x.Order).HasForeignKey<Payment>(x => x.OrderId);
    }
}

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> b)
    {
        b.Property(x => x.CargoCompany).HasMaxLength(50);
        b.Property(x => x.TrackingNo).HasMaxLength(50);
        // siparişte mağaza başına tek gönderim
        b.HasIndex(x => new { x.OrderId, x.StoreId }).IsUnique();
        b.HasIndex(x => new { x.StoreId, x.Status });
        b.HasOne(x => x.Order).WithMany(x => x.Shipments).HasForeignKey(x => x.OrderId);
        b.HasOne(x => x.Store).WithMany().HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> b)
    {
        b.Property(x => x.ProductName).HasMaxLength(200);
        b.Property(x => x.ImageUrl).HasMaxLength(500);
        b.Property(x => x.Color).HasMaxLength(50);
        b.HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId);
        b.HasOne(x => x.Shipment).WithMany(x => x.Items).HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Listing).WithMany().HasForeignKey(x => x.ListingId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Store).WithMany().HasForeignKey(x => x.StoreId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class TrackingEventConfiguration : IEntityTypeConfiguration<TrackingEvent>
{
    public void Configure(EntityTypeBuilder<TrackingEvent> b)
    {
        b.Property(x => x.Title).HasMaxLength(150);
        b.Property(x => x.Location).HasMaxLength(100);
        b.HasOne(x => x.Order).WithMany(x => x.TrackingEvents).HasForeignKey(x => x.OrderId);
        b.HasOne(x => x.Shipment).WithMany(x => x.TrackingEvents).HasForeignKey(x => x.ShipmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> b)
    {
        b.Property(x => x.Provider).HasMaxLength(50);
        b.Property(x => x.TransactionId).HasMaxLength(100);
        b.Property(x => x.CardLast4).HasMaxLength(4);
    }
}

public class ReturnRequestConfiguration : IEntityTypeConfiguration<ReturnRequest>
{
    public void Configure(EntityTypeBuilder<ReturnRequest> b)
    {
        b.Property(x => x.Note).HasMaxLength(1000);
        b.Property(x => x.SellerNote).HasMaxLength(1000);
        b.HasOne(x => x.OrderItem).WithMany().HasForeignKey(x => x.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.User).WithMany(x => x.ReturnRequests).HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
