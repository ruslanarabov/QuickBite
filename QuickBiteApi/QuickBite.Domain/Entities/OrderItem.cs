namespace QuickBite.Domain.Entities;

public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }

    public Order Order { get; set; } = null!;

    public Guid ProductId { get; set; }

    public Product Product { get; set; } = null!;

    public string ProductNameSnapshot { get; set; } = string.Empty;

    public decimal BasePriceSnapshot { get; set; }

    public int Quantity { get; set; } = 1;

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public ICollection<OrderItemIngredient> Ingredients { get; set; } = new List<OrderItemIngredient>();
}
