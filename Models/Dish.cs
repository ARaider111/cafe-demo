using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cafe_demo.Models;

[Table("Dishes")]
public class Dish
{
    [Key]
    public int DishId { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = "";

    [Required]
    public string Description { get; set; } = "";

    public decimal? Price { get; set; }

    public ICollection<OrderItem>? OrderItems { get; set; }
}
