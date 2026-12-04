using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EliteDrive.Data;
using EliteDrive.Models;
using EliteDrive.Models.ViewModels;

namespace EliteDrive.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _webHostEnvironment;

    public AdminController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _webHostEnvironment = webHostEnvironment;
    }

    // GET: Admin/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        var totalCars = await _context.Cars.CountAsync();
        var totalBookings = await _context.Bookings.CountAsync();
        var pendingBookings = await _context.Bookings.Where(b => b.Status == "Pending").CountAsync();
        var recentBookings = await _context.Bookings
            .Include(b => b.Car)
            .Include(b => b.User)
            .OrderByDescending(b => b.BookingDate)
            .Take(5)
            .ToListAsync();

        var viewModel = new AdminDashboardViewModel
        {
            TotalCars = totalCars,
            TotalBookings = totalBookings,
            PendingBookings = pendingBookings,
            RecentBookings = recentBookings
        };

        return View(viewModel);
    }

    // GET: Admin/Cars
    public async Task<IActionResult> Cars()
    {
        var cars = await _context.Cars.OrderByDescending(c => c.CreatedAt).ToListAsync();
        return View(cars);
    }

    // GET: Admin/CreateCar
    public IActionResult CreateCar()
    {
        return View();
    }

    // POST: Admin/CreateCar
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCar(Car car, List<IFormFile>? imageFiles)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "img");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Handle main image (first image)
                if (imageFiles != null && imageFiles.Count > 0 && imageFiles[0].Length > 0)
                {
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFiles[0].FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFiles[0].CopyToAsync(fileStream);
                    }

                    car.ImagePath = "/img/" + uniqueFileName;
                }
                else
                {
                    car.ImagePath = "/img/default-car.jpg";
                }

                car.CreatedAt = DateTime.UtcNow;
                _context.Add(car);
                await _context.SaveChangesAsync();

                // Handle additional images
                if (imageFiles != null && imageFiles.Count > 1)
                {
                    for (int i = 1; i < imageFiles.Count; i++)
                    {
                        if (imageFiles[i].Length > 0)
                        {
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFiles[i].FileName);
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await imageFiles[i].CopyToAsync(fileStream);
                            }

                            var carImage = new CarImage
                            {
                                CarId = car.Id,
                                ImagePath = "/img/" + uniqueFileName,
                                DisplayOrder = i
                            };

                            _context.CarImages.Add(carImage);
                        }
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["Success"] = "Car added successfully!";
                return RedirectToAction(nameof(Cars));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error saving car: " + ex.Message;
                return View(car);
            }
        }
        return View(car);
    }

    // GET: Admin/EditCar/5
    public async Task<IActionResult> EditCar(int? id)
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
        return View(car);
    }

    // POST: Admin/EditCar/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCar(int id, Car car, List<IFormFile>? imageFiles)
    {
        if (id != car.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                var uploadsFolder = Path.Combine(_webHostEnvironment.WebRootPath, "img");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                // Handle main image update
                if (imageFiles != null && imageFiles.Count > 0 && imageFiles[0].Length > 0)
                {
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFiles[0].FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFiles[0].CopyToAsync(fileStream);
                    }

                    // Delete old main image if it exists and is not the default
                    if (!string.IsNullOrEmpty(car.ImagePath) && !car.ImagePath.Contains("default-car.jpg"))
                    {
                        var oldImagePath = Path.Combine(_webHostEnvironment.WebRootPath, car.ImagePath.TrimStart('/'));
                        if (System.IO.File.Exists(oldImagePath))
                        {
                            System.IO.File.Delete(oldImagePath);
                        }
                    }

                    car.ImagePath = "/img/" + uniqueFileName;
                }

                // Handle additional images
                if (imageFiles != null && imageFiles.Count > 1)
                {
                    var existingImages = await _context.CarImages.Where(ci => ci.CarId == car.Id).ToListAsync();
                    var maxDisplayOrder = existingImages.Any() ? existingImages.Max(ci => ci.DisplayOrder) : 0;

                    for (int i = 1; i < imageFiles.Count; i++)
                    {
                        if (imageFiles[i].Length > 0)
                        {
                            var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFiles[i].FileName);
                            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await imageFiles[i].CopyToAsync(fileStream);
                            }

                            var carImage = new CarImage
                            {
                                CarId = car.Id,
                                ImagePath = "/img/" + uniqueFileName,
                                DisplayOrder = maxDisplayOrder + i
                            };

                            _context.CarImages.Add(carImage);
                        }
                    }
                }

                car.UpdatedAt = DateTime.UtcNow;
                _context.Update(car);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Car updated successfully!";
                return RedirectToAction(nameof(Cars));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CarExists(car.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
        }
        return View(car);
    }

    // GET: Admin/DeleteCar/5
    public async Task<IActionResult> DeleteCar(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var car = await _context.Cars.FirstOrDefaultAsync(m => m.Id == id);
        if (car == null)
        {
            return NotFound();
        }

        return View(car);
    }

    // POST: Admin/DeleteCar/5
    [HttpPost, ActionName("DeleteCar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCarConfirmed(int id)
    {
        var car = await _context.Cars.FindAsync(id);
        if (car != null)
        {
            // Delete image file if it exists and is not the default
            if (!string.IsNullOrEmpty(car.ImagePath) && !car.ImagePath.Contains("default-car.jpg"))
            {
                var imagePath = Path.Combine(_webHostEnvironment.WebRootPath, car.ImagePath.TrimStart('/'));
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Cars.Remove(car);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Car deleted successfully!";
        }
        return RedirectToAction(nameof(Cars));
    }

    // GET: Admin/Bookings
    public async Task<IActionResult> Bookings()
    {
        var bookings = await _context.Bookings
            .Include(b => b.Car)
            .Include(b => b.User)
            .OrderByDescending(b => b.BookingDate)
            .ToListAsync();
        return View(bookings);
    }

    // POST: Admin/UpdateBookingStatus
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateBookingStatus(int id, string status)
    {
        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }

        booking.Status = status;
        await _context.SaveChangesAsync();
        TempData["Success"] = "Booking status updated successfully!";
        return RedirectToAction(nameof(Bookings));
    }

    private bool CarExists(int id)
    {
        return _context.Cars.Any(e => e.Id == id);
    }
}