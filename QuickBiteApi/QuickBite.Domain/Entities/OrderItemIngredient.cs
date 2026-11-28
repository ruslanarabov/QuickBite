namespace QuickBite.Domain.Entities;

public class OrderItemIngredient : BaseEntity
{
    public Guid OrderItemId { get; set; }

    public OrderItem OrderItem { get; set; } = null!;

    public Guid IngredientId { get; set; }

    public Ingredient Ingredient { get; set; } = null!;

    public string IngredientNameSnapshot { get; set; } = string.Empty;

    public decimal PriceDifferenceSnapshot { get; set; }

    public bool IsAdded { get; set; }
}
