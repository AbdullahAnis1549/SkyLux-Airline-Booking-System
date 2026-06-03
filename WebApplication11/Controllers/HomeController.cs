using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.Models.ViewModels;

namespace WebApplication11.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? fromCity, string? toCity, DateTime? departureDate, string? returnDate, string? tripType, string? search)
        {
            var model = new FlightSearchViewModel
            {
                FromCity = fromCity?.Trim(),
                ToCity = toCity?.Trim(),
                DepartureDate = departureDate,
                HeroImages = await _context.HeroImages.Where(i => i.IsActive).ToListAsync()
            };

            // Seed default images if none exist
            if (!model.HeroImages.Any())
            {
                var defaults = new List<HeroImage>
                {
                    new HeroImage { ImageUrl = "https://images.unsplash.com/photo-1436491865332-7a61a109c05?q=80&w=2074&auto=format&fit=crop" },
                    new HeroImage { ImageUrl = "https://images.unsplash.com/photo-1542296332-2e4473faf563?q=80&w=2070&auto=format&fit=crop" },
                    new HeroImage { ImageUrl = "https://images.unsplash.com/photo-1521567097888-2c5fc40a8660?q=80&w=2069&auto=format&fit=crop" }
                };
                _context.HeroImages.AddRange(defaults);
                await _context.SaveChangesAsync();
                model.HeroImages = defaults;
            }

            if (!string.IsNullOrEmpty(search))
            {
                var validationError = ValidateSearch(model.FromCity, model.ToCity, model.DepartureDate, returnDate, tripType);
                if (validationError != null)
                {
                    model.SearchError = validationError;
                    return View(model);
                }
            }
            else
            {
                return View(model);
            }

            var query = _context.Flights
                .Where(f => f.DepartureTime > DateTime.Now)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(model.FromCity))
            {
                query = query.Where(f => f.DepartureCity.Contains(model.FromCity));
            }

            if (!string.IsNullOrWhiteSpace(model.ToCity))
            {
                query = query.Where(f => f.ArrivalCity.Contains(model.ToCity));
            }

            if (model.DepartureDate.HasValue)
            {
                var targetDate = model.DepartureDate.Value.Date;
                query = query.Where(f => f.DepartureTime.Date == targetDate);
            }

            model.Flights = await query
                .OrderBy(f => f.DepartureTime)
                .ToListAsync();

            return View(model);
        }

        private static string? ValidateSearch(string? fromCity, string? toCity, DateTime? departureDate, string? returnDate, string? tripType)
        {
            if (string.IsNullOrWhiteSpace(fromCity) || fromCity.Trim().Length < 2)
                return "Please enter a valid departure city or airport.";

            if (string.IsNullOrWhiteSpace(toCity) || toCity.Trim().Length < 2)
                return "Please enter a valid arrival city or airport.";

            if (fromCity.Trim().Equals(toCity.Trim(), StringComparison.OrdinalIgnoreCase))
                return "Departure and arrival cities cannot be the same.";

            if (!departureDate.HasValue)
                return "Please select a departure date.";

            if (departureDate.Value.Date < DateTime.Today)
                return "Departure date cannot be in the past.";

            var isReturn = string.IsNullOrEmpty(tripType) || tripType.Equals("return", StringComparison.OrdinalIgnoreCase);
            if (isReturn)
            {
                if (string.IsNullOrWhiteSpace(returnDate))
                    return "Please select a return date for a return trip.";

                if (DateTime.TryParse(returnDate, out var parsedReturn) && parsedReturn.Date < departureDate.Value.Date)
                    return "Return date must be on or after the departure date.";
            }

            return null;
        }

        [HttpGet]
        public async Task<IActionResult> FlightList()
        {
            var model = new FlightSearchViewModel
            {
                Flights = await _context.Flights
                    .Where(f => f.DepartureTime > DateTime.Now) // Only future flights
                    .OrderBy(f => f.DepartureTime)
                    .ToListAsync()
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> FlightDetails(int id)
        {
            var flight = await _context.Flights.FirstOrDefaultAsync(f => f.Id == id);
            if (flight == null) return NotFound();

            return View(flight);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpGet]
        public async Task<IActionResult> Offers()
        {
            var offers = await _context.Offers.Where(o => o.IsActive).ToListAsync();
            return View(offers);
        }

    }
}
