using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EliteDrive.Models;

public class CarImage
{
    public int Id { get; set; }

    [Required]
    public int CarId { get; set; }

    [ForeignKey("CarId")]
    public Car Car { get; set; } = null!;

    [Required]
    [StringLength(500)]
    public string ImagePath { get; set; } = string.Empty;

    public int DisplayOrder { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
