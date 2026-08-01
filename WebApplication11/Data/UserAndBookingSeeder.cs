using WebApplication11.Models;

namespace WebApplication11.Data
{
    public static class UserAndBookingSeeder
    {
        public static void SeedUsersAndBookings(ApplicationDbContext context)
        {
            // Only seed if data doesn't already exist
            if (context.Users.Any() || context.Bookings.Any())
            {
                return;
            }

            // Create Admin User
            var adminUser = new ApplicationUser
            {
                Name = "Admin Manager",
                Email = "admin@gmail.com",
                Phone = "+923001234567",
                Password = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                UserRole = "admin",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Admin",
                VerifyStatus = true
            };

            // Create Staff Users
            var staffUser1 = new ApplicationUser
            {
                Name = "Ahmed Hassan",
                Email = "ahmed@gmail.com",
                Phone = "+923219876543",
                Password = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                UserRole = "staff",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Ahmed",
                VerifyStatus = true
            };

            var staffUser2 = new ApplicationUser
            {
                Name = "Fatima Khan",
                Email = "fatima@gmail.com",
                Phone = "+923335555555",
                Password = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                UserRole = "staff",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Fatima",
                VerifyStatus = true
            };

            var staffUser3 = new ApplicationUser
            {
                Name = "Muhammad Ali",
                Email = "ali@gmail.com",
                Phone = "+923457777777",
                Password = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                UserRole = "staff",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Ali",
                VerifyStatus = true
            };

            var staffUser4 = new ApplicationUser
            {
                Name = "Abdullah Anis",
                Email = "abdullahanis266@gmail.com",
                Phone = "+923009999999",
                Password = BCrypt.Net.BCrypt.HashPassword("Staff@123"),
                UserRole = "staff",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Abdullah",
                VerifyStatus = true
            };

            // Create Regular Users (Passengers)
            var user1 = new ApplicationUser
            {
                Name = "Sarah Johnson",
                Email = "sarah@gmail.com",
                Phone = "+923001111111",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Sarah",
                VerifyStatus = true
            };

            var user2 = new ApplicationUser
            {
                Name = "John Smith",
                Email = "john@gmail.com",
                Phone = "+923212222222",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=John",
                VerifyStatus = true
            };

            var user3 = new ApplicationUser
            {
                Name = "Ayesha Malik",
                Email = "ayesha@gmail.com",
                Phone = "+923333333333",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Ayesha",
                VerifyStatus = true
            };

            var user4 = new ApplicationUser
            {
                Name = "Hassan Ahmed",
                Email = "hassan@gmail.com",
                Phone = "+923454444444",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Hassan",
                VerifyStatus = true
            };

            var user5 = new ApplicationUser
            {
                Name = "Emily Wilson",
                Email = "emily@gmail.com",
                Phone = "+923005555555",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Emily",
                VerifyStatus = true
            };

            var user6 = new ApplicationUser
            {
                Name = "Zainab Ali",
                Email = "zainab@gmail.com",
                Phone = "+923216666666",
                Password = BCrypt.Net.BCrypt.HashPassword("User@123"),
                UserRole = "user",
                ImageUrl = "https://api.dicebear.com/7.x/avataaars/svg?seed=Zainab",
                VerifyStatus = true
            };

            context.Users.AddRange(adminUser, staffUser1, staffUser2, staffUser3, staffUser4, user1, user2, user3, user4, user5, user6);
            context.SaveChanges();

            // Get the user IDs after saving
            var admin = context.Users.First(u => u.Email == "admin@gmail.com");
            var staff1 = context.Users.First(u => u.Email == "ahmed@gmail.com");
            var staff2 = context.Users.First(u => u.Email == "fatima@gmail.com");
            var staff4 = context.Users.First(u => u.Email == "abdullahanis266@gmail.com");
            var passUser1 = context.Users.First(u => u.Email == "sarah@gmail.com");
            var passUser2 = context.Users.First(u => u.Email == "john@gmail.com");
            var passUser3 = context.Users.First(u => u.Email == "ayesha@gmail.com");
            var passUser4 = context.Users.First(u => u.Email == "hassan@gmail.com");
            var passUser5 = context.Users.First(u => u.Email == "emily@gmail.com");
            var passUser6 = context.Users.First(u => u.Email == "zainab@gmail.com");

            // Get flights for booking
            var flights = context.Flights.ToList();

            // Create Professional Bookings
            var bookings = new List<Booking>
            {
                // User 1 Bookings
                new Booking
                {
                    UserId = passUser1.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-201")?.Id ?? flights[0].Id,
                    SeatsBooked = 2,
                    TotalAmount = 810,
                    BookingDate = DateTime.Now.AddDays(-10),
                    Status = "Confirmed",
                    PNR = "SL1A2B3C",
                    SeatNumbers = "12A,12B",
                    PaymentStatus = "Paid"
                },
                new Booking
                {
                    UserId = passUser1.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-101")?.Id ?? flights[1].Id,
                    SeatsBooked = 1,
                    TotalAmount = 150,
                    BookingDate = DateTime.Now.AddDays(-7),
                    Status = "Confirmed",
                    PNR = "SL4D5E6F",
                    SeatNumbers = "5C",
                    PaymentStatus = "Paid"
                },

                // User 2 Bookings
                new Booking
                {
                    UserId = passUser2.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-301")?.Id ?? flights[2].Id,
                    SeatsBooked = 3,
                    TotalAmount = 2886,
                    BookingDate = DateTime.Now.AddDays(-20),
                    Status = "Confirmed",
                    PNR = "SL7G8H9I",
                    SeatNumbers = "1A,1B,1C",
                    PaymentStatus = "Paid"
                },
                new Booking
                {
                    UserId = passUser2.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-203")?.Id ?? flights[3].Id,
                    SeatsBooked = 1,
                    TotalAmount = 455,
                    BookingDate = DateTime.Now.AddDays(-15),
                    Status = "Confirmed",
                    PNR = "SL0J1K2L",
                    SeatNumbers = "8D",
                    PaymentStatus = "Paid"
                },

                // User 3 Bookings
                new Booking
                {
                    UserId = passUser3.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-401")?.Id ?? flights[4].Id,
                    SeatsBooked = 2,
                    TotalAmount = 1284,
                    BookingDate = DateTime.Now.AddDays(-12),
                    Status = "Confirmed",
                    PNR = "SL3M4N5O",
                    SeatNumbers = "15A,15B",
                    PaymentStatus = "Paid"
                },
                new Booking
                {
                    UserId = passUser3.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-102")?.Id ?? flights[5].Id,
                    SeatsBooked = 1,
                    TotalAmount = 155,
                    BookingDate = DateTime.Now.AddDays(-3),
                    Status = "Confirmed",
                    PNR = "SL6P7Q8R",
                    SeatNumbers = "22C",
                    PaymentStatus = "Pending"
                },

                // User 4 Bookings
                new Booking
                {
                    UserId = passUser4.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-501")?.Id ?? flights[6].Id,
                    SeatsBooked = 4,
                    TotalAmount = 5196,
                    BookingDate = DateTime.Now.AddDays(-14),
                    Status = "Confirmed",
                    PNR = "SL9S0T1U",
                    SeatNumbers = "2A,2B,2C,2D",
                    PaymentStatus = "Paid"
                },
                new Booking
                {
                    UserId = passUser4.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-103")?.Id ?? flights[7].Id,
                    SeatsBooked = 1,
                    TotalAmount = 160,
                    BookingDate = DateTime.Now.AddDays(-1),
                    Status = "Confirmed",
                    PNR = "SL2V3W4X",
                    SeatNumbers = "11A",
                    PaymentStatus = "Pending"
                },

                // User 5 Bookings
                new Booking
                {
                    UserId = passUser5.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-201")?.Id ?? flights[8].Id,
                    SeatsBooked = 2,
                    TotalAmount = 810,
                    BookingDate = DateTime.Now.AddDays(-9),
                    Status = "Confirmed",
                    PNR = "SL5Y6Z7A",
                    SeatNumbers = "18A,18B",
                    PaymentStatus = "Paid"
                },

                // User 6 Bookings
                new Booking
                {
                    UserId = passUser6.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-104")?.Id ?? flights[9].Id,
                    SeatsBooked = 1,
                    TotalAmount = 120,
                    BookingDate = DateTime.Now.AddDays(-6),
                    Status = "Confirmed",
                    PNR = "SL8B9C0D",
                    SeatNumbers = "7E",
                    PaymentStatus = "Paid"
                },
                new Booking
                {
                    UserId = passUser6.Id,
                    FlightId = flights.FirstOrDefault(f => f.FlightNumber == "SL-205")?.Id ?? flights[10].Id,
                    SeatsBooked = 1,
                    TotalAmount = 475,
                    BookingDate = DateTime.Now.AddDays(-2),
                    Status = "Confirmed",
                    PNR = "SL1E2F3G",
                    SeatNumbers = "20C",
                    PaymentStatus = "Pending"
                }
            };

            context.Bookings.AddRange(bookings);
            context.SaveChanges();
        }
    }
}
