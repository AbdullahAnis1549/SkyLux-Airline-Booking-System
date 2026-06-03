using System.ComponentModel.DataAnnotations;

namespace WebApplication11.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int UserId { get; set; }
        public ApplicationUser User { get; set; } = null!;

        public int FlightId { get; set; }
        public Flight Flight { get; set; } = null!;

        [Range(1, 10)]
        public int SeatsBooked { get; set; }

        [Range(0.01, 1000000)]
        public decimal TotalAmount { get; set; }

        public DateTime BookingDate { get; set; }

        [Required]
        [StringLength(30)]
        public string Status { get; set; } = "Confirmed";

        [StringLength(10)]
        public string PNR { get; set; } = string.Empty;

        [StringLength(100)]
        public string SeatNumbers { get; set; } = string.Empty; // e.g. "12A,12B"

        [StringLength(30)]
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Refunded
    }
}
