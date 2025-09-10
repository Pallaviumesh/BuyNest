namespace BuyNest.API.DTOs
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int CategoryId { get; set; }
        public int SellerId { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class ProductReadDto
    {
        public int ProductId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string CategoryName { get; set; } = "";
        public string SellerName { get; set; } = "";
        public string? ImageUrl { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
