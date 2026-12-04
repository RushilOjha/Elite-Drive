using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EliteDrive.Models;

public class Booking
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;

    [ForeignKey("UserId")]
    public ApplicationUser User { get; set; } = null!;

    [Required]
    public int CarId { get; set; }

    [ForeignKey("CarId")]
    public Car Car { get; set; } = null!;

    [Required]
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;

    [Required]
    [StringLength(500)]
    public string Message { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending";
}
