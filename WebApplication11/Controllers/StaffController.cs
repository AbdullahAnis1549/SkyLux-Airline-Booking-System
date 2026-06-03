using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication11.Data;
using WebApplication11.Models;

namespace WebApplication11.Controllers
{
    public class StaffController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StaffController(ApplicationDbContext context)
        {
            _context = context;
        }

        private bool IsAuthorized()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrWhiteSpace(role) && 
                   (role.Equals("staff", StringComparison.OrdinalIgnoreCase) || 
                    role.Equals("admin", StringComparison.OrdinalIgnoreCase));
        }

        [HttpGet]
        public IActionResult GateControl()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpGet]
        public IActionResult Announcements()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var today = DateTime.Now.Date;
            var model = new StaffDashboardViewModel
            {
                TodayFlights = await _context.Flights
                    .Where(f => f.DepartureTime.Date == today)
                    .OrderBy(f => f.DepartureTime)
                    .ToListAsync(),
                PendingCheckins = await _context.Bookings
                    .Where(b => b.Status == "Confirmed" && b.Flight.DepartureTime.Date == today)
                    .CountAsync(),
                RecentCheckins = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Flight)
                    .Where(b => b.Flight.DepartureTime.Date == today)
                    .OrderByDescending(b => b.BookingDate)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> VerifyBookings(string? pnr, int? flightId)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var query = _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight)
                .AsQueryable();

            if (!string.IsNullOrEmpty(pnr))
            {
                query = query.Where(b => b.PNR == pnr);
            }
            else if (flightId.HasValue)
            {
                query = query.Where(b => b.FlightId == flightId.Value);
            }
            else
            {
                var today = DateTime.Now.Date;
                query = query.Where(b => b.Flight.DepartureTime.Date == today);
            }

            var bookings = await query.OrderByDescending(b => b.BookingDate).ToListAsync();
            ViewBag.PNR = pnr;
            ViewBag.FlightId = flightId;
            return View(bookings);
        }

        [HttpGet]
        public async Task<IActionResult> DownloadManifest(int flightId)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var bookings = await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight)
                .Where(b => b.FlightId == flightId)
                .ToListAsync();

            if (!bookings.Any())
            {
                TempData["ErrorMessage"] = "Is flight ke liye abhi koi booking mojood nahi hai, isliye manifest download nahi ho sakta.";
                return RedirectToAction(nameof(Dashboard));
            }

            var flight = await _context.Flights.FindAsync(flightId);
            var csv = new System.Text.StringBuilder();
            csv.AppendLine($"Flight Manifesto: {flight?.FlightNumber} - {flight?.DepartureCity} to {flight?.ArrivalCity}");
            csv.AppendLine($"Departure: {flight?.DepartureTime.ToString("dd MMM yyyy HH:mm")}");
            csv.AppendLine("");
            csv.AppendLine("PNR,Passenger Name,Email,Seats,Status");

            foreach (var b in bookings)
            {
                csv.AppendLine($"{b.PNR},{b.User.Name},{b.User.Email},\"{b.SeatNumbers}\",{b.Status}");
            }

            var fileName = $"Manifest_{flight?.FlightNumber}_{DateTime.Now:yyyyMMdd}.csv";
            return File(System.Text.Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", fileName);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateFlightStatus(int flightId, string status)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var flight = await _context.Flights.FindAsync(flightId);
            if (flight != null)
            {
                flight.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Flight {flight.FlightNumber} status updated to {status}.";
            }
            return RedirectToAction(nameof(Dashboard));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int bookingId, string status)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Account");

            var booking = await _context.Bookings.Include(b => b.Flight).FirstOrDefaultAsync(b => b.Id == bookingId);
            if (booking != null)
            {
                booking.Status = status;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Booking {booking.PNR} status updated to {status}.";
                return RedirectToAction(nameof(VerifyBookings), new { flightId = booking.FlightId });
            }

            return RedirectToAction(nameof(VerifyBookings));
        }
    }

    public class StaffDashboardViewModel
    {
        public List<Flight> TodayFlights { get; set; } = new();
        public int PendingCheckins { get; set; }
        public List<Booking> RecentCheckins { get; set; } = new();
    }
}
