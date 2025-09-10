namespace BuyNest.API.Models;

public class Payment : BaseAuditable
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int PaymentTypeId { get; set; } // FK -> TypeCddmt
    public TypeCddmt PaymentType { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Success";
}
