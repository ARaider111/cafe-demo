using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cafe_demo.Models;

[Table("Order_items")]
public class OrderItem
{
    [Key]
    public int OrderItemId { get; set; }

    [ForeignKey(nameof(Order))]
    public int FkOrderId { get; set; }
    public Order Order { get; set; }

    [ForeignKey(nameof(Dish))]
    public int FkDishId { get; set; }
    public Dish Dish { get; set; }

    [Required]
    public int Count { get; set; } = 1;

    [Required]
    public bool Status { get; set; }
}