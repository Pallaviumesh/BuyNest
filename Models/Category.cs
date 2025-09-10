namespace BuyNest.API.Models;

public class Category : BaseAuditable
{
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
