namespace BuyNest.API.Models
{
    public abstract class BaseAuditable
    {
        public DateTime CreatedDate { get; set; }   // no default
        public string CreatedBy { get; set; } = "System";
        public DateTime? UpdatedDate { get; set; }
        public string? UpdatedBy { get; set; }
    }
}
