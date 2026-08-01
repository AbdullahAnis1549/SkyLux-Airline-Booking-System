using WebApplication11.Models;
using Microsoft.EntityFrameworkCore;

namespace WebApplication11.Data
{
    public static class DataSeeder
    {
        public static void SeedData(ApplicationDbContext context)
        {
            // Only seed if data doesn't already exist
            if (context.Flights.Any() || context.Offers.Any() || context.HeroImages.Any())
            {
                return;
            }

            // Seed Flights - Professional Data
            var flights = new List<Flight>
            {
                // Domestic Pakistan Flights
                new Flight
                {
                    FlightNumber = "SL-101",
                    DepartureCity = "Karachi",
                    ArrivalCity = "Islamabad",
                    DepartureTime = DateTime.Now.AddDays(1).AddHours(8),
                    ArrivalTime = DateTime.Now.AddDays(1).AddHours(10),
                    TotalSeats = 180,
                    Price = 150,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-102",
                    DepartureCity = "Islamabad",
                    ArrivalCity = "Karachi",
                    DepartureTime = DateTime.Now.AddDays(1).AddHours(14),
                    ArrivalTime = DateTime.Now.AddDays(1).AddHours(16),
                    TotalSeats = 180,
                    Price = 155,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-103",
                    DepartureCity = "Lahore",
                    ArrivalCity = "Karachi",
                    DepartureTime = DateTime.Now.AddDays(2).AddHours(9),
                    ArrivalTime = DateTime.Now.AddDays(2).AddHours(11),
                    TotalSeats = 200,
                    Price = 160,
                    Status = "Scheduled"
                },

                // International Flights - Middle East
                new Flight
                {
                    FlightNumber = "SL-201",
                    DepartureCity = "Karachi",
                    ArrivalCity = "Dubai",
                    DepartureTime = DateTime.Now.AddDays(1).AddHours(22),
                    ArrivalTime = DateTime.Now.AddDays(2).AddHours(2),
                    TotalSeats = 250,
                    Price = 405,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-202",
                    DepartureCity = "Dubai",
                    ArrivalCity = "Karachi",
                    DepartureTime = DateTime.Now.AddDays(3).AddHours(6),
                    ArrivalTime = DateTime.Now.AddDays(3).AddHours(10),
                    TotalSeats = 250,
                    Price = 410,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-203",
                    DepartureCity = "Islamabad",
                    ArrivalCity = "Jeddah",
                    DepartureTime = DateTime.Now.AddDays(2).AddHours(7),
                    ArrivalTime = DateTime.Now.AddDays(2).AddHours(9),
                    TotalSeats = 220,
                    Price = 455,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-204",
                    DepartureCity = "Jeddah",
                    ArrivalCity = "Islamabad",
                    DepartureTime = DateTime.Now.AddDays(4).AddHours(15),
                    ArrivalTime = DateTime.Now.AddDays(4).AddHours(19),
                    TotalSeats = 220,
                    Price = 450,
                    Status = "Scheduled"
                },

                // International Flights - Europe
                new Flight
                {
                    FlightNumber = "SL-301",
                    DepartureCity = "Karachi",
                    ArrivalCity = "London",
                    DepartureTime = DateTime.Now.AddDays(1).AddHours(20),
                    ArrivalTime = DateTime.Now.AddDays(2).AddHours(14),
                    TotalSeats = 280,
                    Price = 962,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-302",
                    DepartureCity = "London",
                    ArrivalCity = "Karachi",
                    DepartureTime = DateTime.Now.AddDays(5).AddHours(10),
                    ArrivalTime = DateTime.Now.AddDays(6).AddHours(6),
                    TotalSeats = 280,
                    Price = 965,
                    Status = "Scheduled"
                },

                // International Flights - Asia
                new Flight
                {
                    FlightNumber = "SL-401",
                    DepartureCity = "Islamabad",
                    ArrivalCity = "Kuala Lumpur",
                    DepartureTime = DateTime.Now.AddDays(2).AddHours(18),
                    ArrivalTime = DateTime.Now.AddDays(3).AddHours(6),
                    TotalSeats = 260,
                    Price = 642,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-402",
                    DepartureCity = "Kuala Lumpur",
                    ArrivalCity = "Islamabad",
                    DepartureTime = DateTime.Now.AddDays(6).AddHours(22),
                    ArrivalTime = DateTime.Now.AddDays(7).AddHours(4),
                    TotalSeats = 260,
                    Price = 640,
                    Status = "Scheduled"
                },

                // International Flights - USA
                new Flight
                {
                    FlightNumber = "SL-501",
                    DepartureCity = "Karachi",
                    ArrivalCity = "New York",
                    DepartureTime = DateTime.Now.AddDays(1).AddHours(19),
                    ArrivalTime = DateTime.Now.AddDays(2).AddHours(12),
                    TotalSeats = 300,
                    Price = 1299,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-502",
                    DepartureCity = "New York",
                    ArrivalCity = "Karachi",
                    DepartureTime = DateTime.Now.AddDays(7).AddHours(8),
                    ArrivalTime = DateTime.Now.AddDays(8).AddHours(2),
                    TotalSeats = 300,
                    Price = 1305,
                    Status = "Scheduled"
                },

                // Additional flights for variety
                new Flight
                {
                    FlightNumber = "SL-104",
                    DepartureCity = "Peshawar",
                    ArrivalCity = "Islamabad",
                    DepartureTime = DateTime.Now.AddDays(3).AddHours(10),
                    ArrivalTime = DateTime.Now.AddDays(3).AddHours(11),
                    TotalSeats = 150,
                    Price = 120,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-105",
                    DepartureCity = "Multan",
                    ArrivalCity = "Lahore",
                    DepartureTime = DateTime.Now.AddDays(4).AddHours(7),
                    ArrivalTime = DateTime.Now.AddDays(4).AddHours(8),
                    TotalSeats = 140,
                    Price = 100,
                    Status = "Scheduled"
                },
                new Flight
                {
                    FlightNumber = "SL-205",
                    DepartureCity = "Lahore",
                    ArrivalCity = "Abu Dhabi",
                    DepartureTime = DateTime.Now.AddDays(5).AddHours(11),
                    ArrivalTime = DateTime.Now.AddDays(5).AddHours(14),
                    TotalSeats = 240,
                    Price = 475,
                    Status = "Scheduled"
                }
            };

            context.Flights.AddRange(flights);

            // Seed Offers - Professional Promotions
            var offers = new List<Offer>
            {
                new Offer
                {
                    Title = "Early Bird Summer Sale",
                    Description = "Book your flights 30 days in advance and save up to 30% on all routes. Valid for all cabin classes. Limited time offer!",
                    DiscountPercentage = 30,
                    ImageUrl = "https://images.unsplash.com/photo-1436491865332-7a61a109c05?q=80&w=800&auto=format&fit=crop",
                    IsActive = true
                },
                new Offer
                {
                    Title = "Family Package Discount",
                    Description = "Travel with your family and get special discounts. When you book 4 or more passengers together, enjoy 20% off on each ticket plus free upgrades.",
                    DiscountPercentage = 20,
                    ImageUrl = "https://images.unsplash.com/photo-1513635269975-59663e0ac1ad?q=80&w=800&auto=format&fit=crop",
                    IsActive = true
                },
                new Offer
                {
                    Title = "Business Class Upgrade",
                    Description = "Upgrade to Business Class and enjoy premium amenities including priority boarding, free checked luggage, and access to exclusive lounges at 50% off.",
                    DiscountPercentage = 50,
                    ImageUrl = "https://images.unsplash.com/photo-1512453979798-5ea266f8880c?q=80&w=800&auto=format&fit=crop",
                    IsActive = true
                },
                new Offer
                {
                    Title = "Round Trip Savings",
                    Description = "Book round trip flights and save 25% on your return journey. Perfect for business travelers and holiday makers.",
                    DiscountPercentage = 25,
                    ImageUrl = "https://images.unsplash.com/photo-1552573238-56e57d3a3df0?q=80&w=800&auto=format&fit=crop",
                    IsActive = true
                },
                new Offer
                {
                    Title = "Last Minute Flash Sale",
                    Description = "Book within 7 days of departure and get instant savings on selected flights. Limited seats available!",
                    DiscountPercentage = 15,
                    ImageUrl = "https://images.unsplash.com/photo-1506905925346-21bda4d32df4?q=80&w=800&auto=format&fit=crop",
                    IsActive = true
                }
            };

            context.Offers.AddRange(offers);

            // Seed Hero Images
            var heroImages = new List<HeroImage>
            {
                new HeroImage
                {
                    ImageUrl = "https://images.unsplash.com/photo-1436491865332-7a61a109c05?q=80&w=2074&auto=format&fit=crop",
                    IsActive = true
                },
                new HeroImage
                {
                    ImageUrl = "https://images.unsplash.com/photo-1469854523086-cc02fe5d8800?q=80&w=2074&auto=format&fit=crop",
                    IsActive = true
                },
                new HeroImage
                {
                    ImageUrl = "https://images.unsplash.com/photo-1442881451cb759271eeded3f5db37e9?q=80&w=2074&auto=format&fit=crop",
                    IsActive = true
                }
            };

            context.HeroImages.AddRange(heroImages);
            context.SaveChanges();
        }
    }
}
