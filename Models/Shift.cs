using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace cafe_demo.Models;

public class Shift
{
    [Key]
    public int ShiftId { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public int Duration { get; set; }

    public ICollection<ShiftUser>? ShiftUsers { get; set; }
}