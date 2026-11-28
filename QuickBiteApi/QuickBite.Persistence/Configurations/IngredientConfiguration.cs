using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using QuickBite.Domain.Entities;

namespace QuickBite.Persistence.Configurations;

public sealed class IngredientConfiguration : IEntityTypeConfiguration<Ingredient>
{
    public void Configure(EntityTypeBuilder<Ingredient> builder)
    {
        builder.ConfigureBaseEntity();
        builder.Property(ingredient => ingredient.Name).HasMaxLength(120).IsRequired();
        builder.Property(ingredient => ingredient.Price).HasPrecision(10, 2).IsRequired();
        builder.Property(ingredient => ingredient.IsActive).IsRequired();
        builder.ToTable(table => table.HasCheckConstraint("CK_Ingredients_Price_NonNegative", "\"Price\" >= 0"));
        builder.HasIndex(ingredient => ingredient.Name).IsUnique();
    }
}
