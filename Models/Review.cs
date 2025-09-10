namespace BuyNest.API.Models;

public class Review : BaseAuditable
{
    public int ReviewId { get; set; }
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public int Rating { get; set; } // 1..5
    public string? Comment { get; set; }
}
