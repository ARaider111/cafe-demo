using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cafe_demo.Models;

[Table("Orders")]
public class Order
{
    [Key]
    public int OrderId { get; set; }

    [Required]
    public int NumberTable { get; set; }

    [ForeignKey(nameof(User))]
    public int FkUserId { get; set; }
    public User User { get; set; }

    // status BOOLEAN → лучше сделать enum, но оставляю bool как у вас
    [Required]
    public bool Status { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? IssuedAt { get; set; }

    // payment_method BOOLEAN — 0 = наличные, 1 = безнал
    [Required]
    public bool PaymentMethod { get; set; }

    public ICollection<OrderItem>? OrderItems { get; set; }
}