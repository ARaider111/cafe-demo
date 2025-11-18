using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cafe_demo.Models;

[Table("Users", Schema = "public")]
public class User
{
    [Key]
    public int UserId { get; set; }

    [Required, MaxLength(50)]
    public string Username { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    [Required, MaxLength(50)]
    public string FName { get; set; } = "";

    [Required, MaxLength(50)]
    public string LName { get; set; } = "";

    public string? Patronymic { get; set; }

    [Required]
    public Roles Role { get; set; }

    [Required]
    public bool Status { get; set; }

    [Required]
    public string Photo { get; set; } = "";

    [Required]
    public string ContractSkan { get; set; } = "";

    public ICollection<Order>? Orders { get; set; }
    public ICollection<ShiftUser>? ShiftUsers { get; set; }
}
