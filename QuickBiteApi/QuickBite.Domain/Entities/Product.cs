namespace QuickBite.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public decimal BasePrice { get; set; }

    public bool IsActive { get; set; } = true;

    public Guid CategoryId { get; set; }

    public Category Category { get; set; } = null!;

    public ICollection<ProductIngredient> ProductIngredients { get; set; } = new List<ProductIngredient>();

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
