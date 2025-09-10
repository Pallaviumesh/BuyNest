public class ClassTypeCreateDto
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
}

public class ClassTypeReadDto
{
    public int ClassTypeId { get; set; }
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public List<TypeCddmtReadDto> TypeCodes { get; set; } = new();
}


