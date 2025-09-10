namespace BuyNest.API.DTOs
{
    public class PaymentCreateDto
    {
        public int OrderId { get; set; }
        public int PaymentTypeId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Success";
    }

    public class PaymentReadDto
    {
        public int PaymentId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PaymentType { get; set; } = "";
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string Status { get; set; } = "";
    }
}
