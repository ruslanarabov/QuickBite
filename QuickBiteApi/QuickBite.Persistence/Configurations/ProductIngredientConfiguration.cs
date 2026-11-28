using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Entities;

namespace QuickBite.Persistence.Configurations;

public sealed class ProductIngredientConfiguration : IEntityTypeConfiguration<ProductIngredient>
{
    public void Configure(EntityTypeBuilder<ProductIngredient> builder)
    {
        builder.ConfigureBaseEntity();
        builder.Property(link => link.IsDefault).IsRequired();
        builder.Property(link => link.IsRemovable).IsRequired();
        builder.Property(link => link.IsAddable).IsRequired();
        builder.HasIndex(link => new { link.ProductId, link.IngredientId }).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint(
            "CK_ProductIngredients_CustomizationRules",
            "NOT (\"IsRemovable\" AND \"IsAddable\") AND (\"IsDefault\" OR NOT \"IsRemovable\")"));
        builder.HasOne(link => link.Product)
            .WithMany(product => product.ProductIngredients)
            .HasForeignKey(link => link.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(link => link.Ingredient)
            .WithMany(ingredient => ingredient.ProductIngredients)
            .HasForeignKey(link => link.IngredientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
