namespace QuickBite.Domain.Entities;

public class ProductIngredient : BaseEntity
{
    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public Guid IngredientId { get; set; }

    public Ingredient Ingredient { get; set; } = null!;

    public bool IsDefault { get; set; }

    public bool IsRemovable { get; set; }

    public bool IsAddable { get; set; }
}
