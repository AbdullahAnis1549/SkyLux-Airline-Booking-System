using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.Models.ViewModels;

namespace WebApplication11.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AdminController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var model = new AdminDashboardViewModel
            {
                TotalFlights = await _context.Flights.CountAsync(),
                TotalBookings = await _context.Bookings.CountAsync(),
                TotalRevenue = await _context.Bookings.Where(b => b.Status == "Confirmed").SumAsync(b => (decimal?)b.TotalAmount) ?? 0,
                ActiveUsers = await _context.Users.CountAsync(),
                RecentBookings = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Flight)
                    .OrderByDescending(b => b.BookingDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> ManageFlights()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var flights = await _context.Flights.OrderBy(f => f.DepartureTime).ToListAsync();
            return View(flights);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFlight(Flight flight)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid) return RedirectToAction(nameof(ManageFlights));

            _context.Flights.Add(flight);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageFlights));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFlight(Flight flight)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var existing = await _context.Flights.FindAsync(flight.Id);
            if (existing == null) return NotFound();

            existing.FlightNumber = flight.FlightNumber;
            existing.DepartureCity = flight.DepartureCity;
            existing.ArrivalCity = flight.ArrivalCity;
            existing.DepartureTime = flight.DepartureTime;
            existing.ArrivalTime = flight.ArrivalTime;
            existing.TotalSeats = flight.TotalSeats;
            existing.Price = flight.Price;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageFlights));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFlight(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var flight = await _context.Flights.FindAsync(id);
            if (flight == null) return NotFound();

            _context.Flights.Remove(flight);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageFlights));
        }

        public async Task<IActionResult> ViewBookings()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> ManageOffers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var offers = await _context.Offers.ToListAsync();
            return View(offers);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOffer(Offer offer, IFormFile? ImageFile)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var account = new CloudinaryDotNet.Account(
                        _configuration["CloudinarySettings:CloudName"],
                        _configuration["CloudinarySettings:ApiKey"],
                        _configuration["CloudinarySettings:ApiSecret"]
                    );
                    var cloudinary = new CloudinaryDotNet.Cloudinary(account);

                    using var stream = ImageFile.OpenReadStream();
                    var uploadParams = new CloudinaryDotNet.Actions.ImageUploadParams()
                    {
                        File = new CloudinaryDotNet.FileDescription(ImageFile.FileName, stream)
                    };

                    var uploadResult = await cloudinary.UploadAsync(uploadParams);
                    offer.ImageUrl = uploadResult.SecureUrl.ToString();
                }

                _context.Offers.Add(offer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageOffers));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateOffer(Offer offer, IFormFile? ImageFile)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            var existing = await _context.Offers.FindAsync(offer.Id);
            if (existing == null) return NotFound();

            existing.Title = offer.Title;
            existing.Description = offer.Description;
            existing.DiscountPercentage = offer.DiscountPercentage;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var account = new CloudinaryDotNet.Account(
                    _configuration["CloudinarySettings:CloudName"],
                    _configuration["CloudinarySettings:ApiKey"],
                    _configuration["CloudinarySettings:ApiSecret"]
                );
                var cloudinary = new CloudinaryDotNet.Cloudinary(account);

                using var stream = ImageFile.OpenReadStream();
                var uploadParams = new CloudinaryDotNet.Actions.ImageUploadParams()
                {
                    File = new CloudinaryDotNet.FileDescription(ImageFile.FileName, stream)
                };

                var uploadResult = await cloudinary.UploadAsync(uploadParams);
                existing.ImageUrl = uploadResult.SecureUrl.ToString();
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(ManageOffers));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleOffer(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var offer = await _context.Offers.FindAsync(id);
            if (offer != null)
            {
                offer.IsActive = !offer.IsActive;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageOffers));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteOffer(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var offer = await _context.Offers.FindAsync(id);
            if (offer != null)
            {
                _context.Offers.Remove(offer);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageOffers));
        }

        [HttpGet]
        public async Task<IActionResult> ManageUsers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var users = await _context.Users.ToListAsync();
            return View(users);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserRole(int userId, string newRole)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            var user = await _context.Users.FindAsync(userId);
            if (user != null)
            {
                user.UserRole = newRole;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageUsers));
        }

        [HttpGet]
        public async Task<IActionResult> ManageHeroImages()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var images = await _context.HeroImages.OrderByDescending(i => i.CreatedAt).ToListAsync();
            return View(images);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateHeroImage(IFormFile ImageFile)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var account = new CloudinaryDotNet.Account(
                    _configuration["CloudinarySettings:CloudName"],
                    _configuration["CloudinarySettings:ApiKey"],
                    _configuration["CloudinarySettings:ApiSecret"]
                );
                var cloudinary = new CloudinaryDotNet.Cloudinary(account);

                using var stream = ImageFile.OpenReadStream();
                var uploadParams = new CloudinaryDotNet.Actions.ImageUploadParams()
                {
                    File = new CloudinaryDotNet.FileDescription(ImageFile.FileName, stream)
                };

                var uploadResult = await cloudinary.UploadAsync(uploadParams);
                var heroImage = new HeroImage { ImageUrl = uploadResult.SecureUrl.ToString() };
                _context.HeroImages.Add(heroImage);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageHeroImages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteHeroImage(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var image = await _context.HeroImages.FindAsync(id);
            if (image != null)
            {
                _context.HeroImages.Remove(image);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ManageHeroImages));
        }

        [HttpGet]
        public async Task<IActionResult> Payments()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            
            var payments = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight)
                .Where(b => b.PaymentStatus == "Paid")
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(payments);
        }

        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrWhiteSpace(role) && role.Equals("admin", StringComparison.OrdinalIgnoreCase);
        }
    }
}
