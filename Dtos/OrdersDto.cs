namespace BuyNest.API.DTOs
{
    public class OrderCreateDto
    {
        public int CustomerId { get; set; }
        public int OrderStatusId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemCreateDto> Items { get; set; } = new();
    }

    public class OrderReadDto
    {
        public int OrderId { get; set; }
        public string CustomerName { get; set; } = "";
        public string OrderStatus { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public decimal TotalAmount { get; set; }
        public List<OrderItemReadDto> Items { get; set; } = new();
    }
}
