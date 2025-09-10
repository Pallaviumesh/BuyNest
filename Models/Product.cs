namespace BuyNest.API.Models;

public class Product : BaseAuditable
{
    public int ProductId { get; set; }
    public int SellerId { get; set; }
    public User Seller { get; set; } = null!;
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public string? ImageUrl { get; set; }   // stores path or URL to product image

    public ICollection<Review> Reviews { get; set; } = new List<Review>();
    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
