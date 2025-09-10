namespace BuyNest.API.Models;

public class Order : BaseAuditable
{
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public DateTime OrderDate { get; set; } = DateTime.UtcNow;

    // now uses TypeCddmt for status
    public int OrderStatusId { get; set; }
    public TypeCddmt OrderStatus { get; set; } = null!;

    public decimal TotalAmount { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}
