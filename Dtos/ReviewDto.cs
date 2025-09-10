namespace BuyNest.API.DTOs
{
    public class ReviewCreateDto
    {
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
    }

    public class ReviewReadDto
    {
        public int ReviewId { get; set; }
        public string ProductName { get; set; } = "";
        public string CustomerName { get; set; } = "";
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
