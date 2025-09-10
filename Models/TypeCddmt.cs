namespace BuyNest.API.Models;

public class TypeCddmt : BaseAuditable
{
    public int TypeCddmtId { get; set; }
    public int ClassTypeId { get; set; }
    public ClassType ClassType { get; set; } = null!;
    public string Code { get; set; } = "";
    public string? Description { get; set; }
}
