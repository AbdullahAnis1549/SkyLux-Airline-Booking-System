using System.ComponentModel.DataAnnotations;
using WebApplication11.Models;

namespace WebApplication11.Models.ViewModels
{
    public class CreateBookingViewModel
    {
        public Flight Flight { get; set; } = null!;

        [Range(1, 10)]
        public int SeatsBooked { get; set; } = 1;
    }
}
