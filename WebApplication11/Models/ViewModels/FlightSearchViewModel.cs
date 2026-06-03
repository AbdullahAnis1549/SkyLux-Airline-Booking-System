using WebApplication11.Models;

namespace WebApplication11.Models.ViewModels
{
    public class FlightSearchViewModel
    {
        public string? FromCity { get; set; }
        public string? ToCity { get; set; }
        public DateTime? DepartureDate { get; set; }
        public string? SearchError { get; set; }
        public List<Flight> Flights { get; set; } = new();
        public List<HeroImage> HeroImages { get; set; } = new();
    }
}
