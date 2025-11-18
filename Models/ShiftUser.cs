using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace cafe_demo.Models;

[Table("Shifts_users")]
public class ShiftUser
{
    [Key]
    public int ShiftUserId { get; set; }

    [ForeignKey(nameof(Shift))]
    public int FkShiftId { get; set; }
    public Shift Shift { get; set; }

    [ForeignKey(nameof(User))]
    public int FkUserId { get; set; }
    public User User { get; set; }
}