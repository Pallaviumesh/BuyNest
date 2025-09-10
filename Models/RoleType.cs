using System.ComponentModel.DataAnnotations;

namespace BuyNest.API.Models;

public class RoleType
{
    [Key]                   // 🔹 explicitly mark as primary key
    public int RoleId { get; set; }

    [Required]
    public string Name { get; set; } = "";

    public string? Description { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}
