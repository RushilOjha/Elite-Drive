using System.ComponentModel.DataAnnotations;

namespace EliteDrive.Models.ViewModels;

public class BookingViewModel
{
    public int CarId { get; set; }
    public string CarName { get; set; } = string.Empty;
    public decimal CarPrice { get; set; }
    public string CarDescription { get; set; } = string.Empty;
    public string CarImagePath { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string Message { get; set; } = string.Empty;
}
