using EliteDrive.Models;

namespace EliteDrive.Models.ViewModels;

public class AdminDashboardViewModel
{
    public int TotalCars { get; set; }
    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public List<Booking> RecentBookings { get; set; } = new();
}
