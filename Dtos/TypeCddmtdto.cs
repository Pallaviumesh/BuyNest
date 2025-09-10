public class TypeCddmtCreateDto
{
    public int ClassTypeId { get; set; }
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
}

public class TypeCddmtReadDto
{
    public int TypeCddmtId { get; set; }
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public string ClassTypeName { get; set; } = null!;
}
