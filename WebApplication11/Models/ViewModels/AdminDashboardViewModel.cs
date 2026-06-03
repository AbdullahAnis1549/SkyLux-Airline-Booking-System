namespace WebApplication11.Models.ViewModels
{
    public class AdminDashboardViewModel
    {
        public int TotalFlights { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public int ActiveUsers { get; set; }
        public List<Booking> RecentBookings { get; set; } = new();
    }
}
