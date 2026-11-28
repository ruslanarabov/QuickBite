using QuickBite.Domain.Enums;

namespace QuickBite.Domain.Entities;

public class Order : BaseEntity
{
    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public OrderType OrderType { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public string? DeliveryAddress { get; set; }

    public decimal Subtotal { get; set; }

    public decimal DiscountRate { get; set; }

    public decimal DiscountAmount { get; set; }

    public decimal DeliveryFee { get; set; }

    public decimal TotalAmount { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
