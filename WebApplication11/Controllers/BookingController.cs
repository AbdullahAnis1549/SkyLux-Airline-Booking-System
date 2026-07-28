using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.Models.ViewModels;
using Stripe.Checkout;

namespace WebApplication11.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> SelectSeat(int flightId)
        {
            if (!TryGetUserId(out _)) return RedirectToAction("Login", "Account");

            var flight = await _context.Flights.FirstOrDefaultAsync(f => f.Id == flightId);
            if (flight == null) return NotFound();

            // Find already booked seats for this flight
            var existingBookings = await _context.Bookings
                .Where(b => b.FlightId == flightId && b.Status == "Confirmed")
                .Select(b => b.SeatNumbers)
                .ToListAsync();

            var bookedSeats = string.Join(",", existingBookings.Where(s => !string.IsNullOrEmpty(s)))
                                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                    .ToList();

            ViewBag.BookedSeats = bookedSeats;
            return View(flight);
        }

        [HttpPost]
        public async Task<IActionResult> Checkout(int flightId, string selectedSeats)
        {
            if (!TryGetUserId(out _)) return RedirectToAction("Login", "Account");
            if (string.IsNullOrEmpty(selectedSeats))
            {
                TempData["ErrorMessage"] = "Please select at least one seat.";
                return RedirectToAction(nameof(SelectSeat), new { flightId });
            }

            var flight = await _context.Flights.FindAsync(flightId);
            if (flight == null) return NotFound();

            var seatArray = selectedSeats.Split(',');
            ViewBag.SelectedSeats = selectedSeats;
            ViewBag.TotalAmount = seatArray.Length * flight.Price;
            ViewBag.SeatsCount = seatArray.Length;

            return View(flight);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCheckoutSession(int flightId, string selectedSeats)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("Login", "Account");

            var flight = await _context.Flights.FindAsync(flightId);
            if (flight == null) return NotFound();

            var seatArray = selectedSeats.Split(',');
            var totalAmount = seatArray.Length * flight.Price;

            var domain = $"{Request.Scheme}://{Request.Host.Value}";
            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(totalAmount * 100), // Stripe expects amount in cents
                            Currency = "usd",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = $"Flight Booking: {flight.FlightNumber} ({flight.DepartureCity} to {flight.ArrivalCity})",
                                Description = $"Seats: {selectedSeats}",
                            },
                        },
                        Quantity = 1,
                    },
                },
                Mode = "payment",
                SuccessUrl = domain + $"/Booking/PaymentSuccess?flightId={flightId}&selectedSeats={selectedSeats}&sessionId={{CHECKOUT_SESSION_ID}}",
                CancelUrl = domain + $"/Booking/Checkout?flightId={flightId}&selectedSeats={selectedSeats}",
            };

            var service = new SessionService();
            Session session = service.Create(options);

            Response.Headers.Append("Location", session.Url);
            return new StatusCodeResult(303);
        }

        [HttpGet]
        public async Task<IActionResult> PaymentSuccess(int flightId, string selectedSeats, string sessionId)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("Login", "Account");

            var service = new SessionService();
            var session = service.Get(sessionId);

            if (session.PaymentStatus == "paid")
            {
                var flight = await _context.Flights.FindAsync(flightId);
                if (flight == null) return NotFound();

                var seatArray = selectedSeats.Split(',');

                // Generate Random PNR
                var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                var pnr = new string(Enumerable.Repeat(chars, 6).Select(s => s[new Random().Next(s.Length)]).ToArray());

                var booking = new Booking
                {
                    UserId = userId,
                    FlightId = flightId,
                    SeatsBooked = seatArray.Length,
                    TotalAmount = seatArray.Length * flight.Price,
                    BookingDate = DateTime.UtcNow,
                    Status = "Confirmed",
                    PNR = pnr,
                    SeatNumbers = selectedSeats,
                    PaymentStatus = "Paid"
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Payment successful! Your PNR is {pnr}.";
                return RedirectToAction(nameof(MyBookings));
            }

            TempData["ErrorMessage"] = "Payment failed or was not completed.";
            return RedirectToAction(nameof(SelectSeat), new { flightId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Obsolete("Use CreateCheckoutSession instead for real Stripe payments")]
        public async Task<IActionResult> ProcessPayment(int flightId, string selectedSeats, string dummyCardNumber)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("Login", "Account");

            var flight = await _context.Flights.FindAsync(flightId);
            if (flight == null) return NotFound();

            var seatArray = selectedSeats.Split(',');

            // Generate Random PNR
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var pnr = new string(Enumerable.Repeat(chars, 6).Select(s => s[new Random().Next(s.Length)]).ToArray());

            var booking = new Booking
            {
                UserId = userId,
                FlightId = flightId,
                SeatsBooked = seatArray.Length,
                TotalAmount = seatArray.Length * flight.Price,
                BookingDate = DateTime.UtcNow,
                Status = "Confirmed",
                PNR = pnr,
                SeatNumbers = selectedSeats,
                PaymentStatus = "Paid"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Payment successful! Your PNR is {pnr}.";
            return RedirectToAction(nameof(MyBookings));
        }

        [HttpGet]
        public async Task<IActionResult> MyBookings()
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("Login", "Account");

            var bookings = await _context.Bookings
                .Include(b => b.Flight)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            return View(bookings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelBooking(int id)
        {
            if (!TryGetUserId(out var userId)) return RedirectToAction("Login", "Account");

            var booking = await _context.Bookings
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);

            if (booking == null) return NotFound();

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Booking cancelled.";
            return RedirectToAction(nameof(MyBookings));
        }

        private bool TryGetUserId(out int userId)
        {
            userId = 0;
            var id = HttpContext.Session.GetString("UserId");
            return !string.IsNullOrWhiteSpace(id) && int.TryParse(id, out userId);
        }
    }
}
