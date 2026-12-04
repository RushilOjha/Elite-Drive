using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EliteDrive.Models;

public class Car
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    [Required]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(500)]
    public string ImagePath { get; set; } = "/img/default-car.jpg";

    // Additional specification fields
    public string? Engine { get; set; }
    public string? Power { get; set; }
    public string? Torque { get; set; }
    public string? Acceleration { get; set; }
    public string? TopSpeed { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? DriveType { get; set; }
    public string? Seats { get; set; }
    public string? Doors { get; set; }
    public string? Color { get; set; }
    public string? Location { get; set; }
    public int? RegYear { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<CarImage> CarImages { get; set; } = new List<CarImage>();
}
