namespace BuyNest.API.DTOs
{
    public class CategoryCreateDto
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class CategoryReadDto
    {
        public int CategoryId { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
