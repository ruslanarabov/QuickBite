using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Entities;

namespace QuickBite.Persistence.Configurations;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ConfigureBaseEntity();
        builder.Property(item => item.ProductNameSnapshot).HasMaxLength(120).IsRequired();
        builder.Property(item => item.BasePriceSnapshot).HasPrecision(10, 2).IsRequired();
        builder.Property(item => item.Quantity).IsRequired();
        builder.Property(item => item.UnitPrice).HasPrecision(10, 2).IsRequired();
        builder.Property(item => item.TotalPrice).HasPrecision(10, 2).IsRequired();
        builder.ToTable(table =>
        {
            table.HasCheckConstraint("CK_OrderItems_Quantity_Positive", "\"Quantity\" > 0");
            table.HasCheckConstraint(
                "CK_OrderItems_Prices_NonNegative",
                "\"BasePriceSnapshot\" >= 0 AND \"UnitPrice\" >= 0 AND \"TotalPrice\" >= 0 AND \"TotalPrice\" = \"UnitPrice\" * \"Quantity\"");
        });
        builder.HasIndex(item => item.OrderId);
        builder.HasIndex(item => item.ProductId);
        builder.HasOne(item => item.Order)
            .WithMany(order => order.OrderItems)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.Product)
            .WithMany(product => product.OrderItems)
            .HasForeignKey(item => item.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
