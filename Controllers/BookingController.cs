using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EliteDrive.Data;
using EliteDrive.Models;
using EliteDrive.Models.ViewModels;
using System.Security.Claims;

namespace EliteDrive.Controllers;

[Authorize]
public class BookingController : Controller
{
    private readonly ApplicationDbContext _context;

    public BookingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Booking/Book/5
    public async Task<IActionResult> Book(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var car = await _context.Cars.FindAsync(id);
        if (car == null)
        {
            return NotFound();
        }

        var viewModel = new BookingViewModel
        {
            CarId = car.Id,
            CarName = car.Name,
            CarPrice = car.Price,
            CarDescription = car.Description,
            CarImagePath = car.ImagePath
        };

        return View(viewModel);
    }

    // POST: Booking/Book
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Book(BookingViewModel model)
    {
        if (ModelState.IsValid)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var booking = new Booking
            {
                UserId = userId ?? string.Empty,
                CarId = model.CarId,
                Message = model.Message,
                BookingDate = DateTime.UtcNow,
                Status = "Pending"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your booking request has been submitted successfully!";
            return RedirectToAction(nameof(MyBookings));
        }

        // If model is invalid, reload the car details
        var car = await _context.Cars.FindAsync(model.CarId);
        if (car != null)
        {
            model.CarName = car.Name;
            model.CarPrice = car.Price;
            model.CarDescription = car.Description;
            model.CarImagePath = car.ImagePath;
        }

        return View(model);
    }

    // GET: Booking/MyBookings
    public async Task<IActionResult> MyBookings()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var bookings = await _context.Bookings
            .Include(b => b.Car)
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();

        return View(bookings);
    }

    // POST: Booking/Cancel/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

        if (booking == null)
        {
            return NotFound();
        }

        if (booking.Status == "Pending")
        {
            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();
            TempData["Success"] = "Booking cancelled successfully!";
        }
        else
        {
            TempData["Error"] = "Cannot cancel a booking that has already been processed.";
        }

        return RedirectToAction(nameof(MyBookings));
    }
}
