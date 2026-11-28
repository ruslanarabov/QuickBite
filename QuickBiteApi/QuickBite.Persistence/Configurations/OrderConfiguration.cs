using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Entities;

namespace QuickBite.Persistence.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ConfigureBaseEntity();
        builder.Property(order => order.OrderType).HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(20).HasDefaultValue(QuickBite.Domain.Enums.OrderStatus.Pending).IsRequired();
        builder.Property(order => order.DeliveryAddress).HasMaxLength(500);
        builder.Property(order => order.Subtotal).HasPrecision(10, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(order => order.DiscountRate).HasPrecision(5, 4).HasDefaultValue(0m).IsRequired();
        builder.Property(order => order.DiscountAmount).HasPrecision(10, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(order => order.DeliveryFee).HasPrecision(10, 2).HasDefaultValue(0m).IsRequired();
        builder.Property(order => order.TotalAmount).HasPrecision(10, 2).HasDefaultValue(0m).IsRequired();
        builder.HasIndex(order => order.UserId);
        builder.ToTable(table =>
        {
            table.HasCheckConstraint(
                "CK_Orders_NonNegativeAmounts",
                "\"Subtotal\" >= 0 AND \"DiscountAmount\" >= 0 AND \"DeliveryFee\" >= 0 AND \"TotalAmount\" >= 0");
            table.HasCheckConstraint(
                "CK_Orders_DiscountRate_Range",
                "\"DiscountRate\" >= 0 AND \"DiscountRate\" <= 1");
            table.HasCheckConstraint(
                "CK_Orders_DeliveryAddress_RequiredForDelivery",
                "\"OrderType\" <> 'Delivery' OR (\"DeliveryAddress\" IS NOT NULL AND length(btrim(\"DeliveryAddress\")) > 0)");
        });
        builder.HasOne(order => order.User)
            .WithMany(user => user.Orders)
            .HasForeignKey(order => order.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasMany(order => order.OrderItems)
            .WithOne(orderItem => orderItem.Order)
            .HasForeignKey(orderItem => orderItem.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
