namespace BuyNest.API.Models;

public class Cart : BaseAuditable
{
    public int CartId { get; set; }
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quantity { get; set; }
}
