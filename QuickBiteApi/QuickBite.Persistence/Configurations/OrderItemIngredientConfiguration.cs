using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Entities;

namespace QuickBite.Persistence.Configurations;

public sealed class OrderItemIngredientConfiguration : IEntityTypeConfiguration<OrderItemIngredient>
{
    public void Configure(EntityTypeBuilder<OrderItemIngredient> builder)
    {
        builder.ConfigureBaseEntity();
        builder.Property(selection => selection.IngredientNameSnapshot).HasMaxLength(120).IsRequired();
        builder.Property(selection => selection.PriceDifferenceSnapshot).HasPrecision(10, 2).IsRequired();
        builder.Property(selection => selection.IsAdded).IsRequired();
        builder.HasIndex(selection => new { selection.OrderItemId, selection.IngredientId }).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint(
            "CK_OrderItemIngredients_AdjustmentSign",
            "(\"IsAdded\" AND \"PriceDifferenceSnapshot\" >= 0) OR (NOT \"IsAdded\" AND \"PriceDifferenceSnapshot\" <= 0)"));
        builder.HasOne(selection => selection.OrderItem)
            .WithMany(item => item.Ingredients)
            .HasForeignKey(selection => selection.OrderItemId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(selection => selection.Ingredient)
            .WithMany()
            .HasForeignKey(selection => selection.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
