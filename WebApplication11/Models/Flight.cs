using System.ComponentModel.DataAnnotations;

namespace WebApplication11.Models
{
    public class Flight
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string FlightNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string DepartureCity { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ArrivalCity { get; set; } = string.Empty;

        public DateTime DepartureTime { get; set; }
        public DateTime ArrivalTime { get; set; }

        [Range(1, int.MaxValue)]
        public int TotalSeats { get; set; }

        [Range(0.01, 1000000)]
        public decimal Price { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Scheduled"; // Statuses: Scheduled, Delayed, Departed, Arrived, Canceled
    }
}
