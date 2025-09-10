namespace BuyNest.API.Models;

public class ClassType : BaseAuditable
{
    
    public int ClassTypeId { get; set; }
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public ICollection<TypeCddmt> TypeCodes { get; set; } = new List<TypeCddmt>();
}
