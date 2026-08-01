# SkyLux Airline - Database Seeding Guide

## Overview
The project is configured with automatic data seeding on application startup. This provides realistic test data for portfolio demonstrations and development.

## Seeded Data

### 1. **Flights** (16 flights)
Professional flight data including:
- **Domestic Pakistan Routes**: Karachi, Islamabad, Lahore, Peshawar, Multan
- **International Routes to Middle East**: Dubai, Jeddah, Abu Dhabi
- **International Routes to Europe**: London
- **International Routes to Asia**: Kuala Lumpur
- **International Routes to USA**: New York

**Flight Details Include:**
- Flight Numbers (SL-101 to SL-502)
- Departure & Arrival Cities
- Departure & Arrival Times (Scheduled for upcoming days)
- Total Seats (140-300 passengers)
- Prices (PKR equivalent in USD)
- Status (Scheduled, Delayed, etc.)

### 2. **Offers** (5 active promotional offers)
- Early Bird Summer Sale (30% discount)
- Family Package Discount (20% discount)
- Business Class Upgrade (50% discount)
- Round Trip Savings (25% discount)
- Last Minute Flash Sale (15% discount)

### 3. **Hero Images** (3 carousel images)
Professional airline industry images for homepage carousel

### 4. **Users** (10 users across all roles)

#### Admin User:
```
Email: admin@gmail.com
Password: Admin@123
Role: Admin
```

#### Staff Users (3):
```
1. Ahmed Hassan (ahmed@gmail.com / Staff@123)
2. Fatima Khan (fatima@gmail.com / Staff@123)
3. Muhammad Ali (ali@gmail.com / Staff@123)
All with role: Staff
```

#### Regular Users / Passengers (6):
```
1. Sarah Johnson (sarah@gmail.com / User@123)
2. John Smith (john@gmail.com / User@123)
3. Ayesha Malik (ayesha@gmail.com / User@123)
4. Hassan Ahmed (hassan@gmail.com / User@123)
5. Emily Wilson (emily@gmail.com / User@123)
6. Zainab Ali (zainab@gmail.com / User@123)
All with role: User
```

### 5. **Bookings** (11 confirmed bookings)
- Multiple bookings per user
- Mix of domestic and international flights
- Various booking statuses (Confirmed, Pending)
- Payment statuses (Paid, Pending)
- Professional PNR codes
- Seat assignments

## Test Scenarios

### User Portal Testing:
- Login with any User account
- View personal bookings (2-3 per user)
- Check booking details, PNR, and seat numbers
- Test profile and account features

### Staff Portal Testing:
- Login with staff account
- View operations dashboard
- Check flight status and passenger check-ins
- Access announcements and gate control

### Admin Portal Testing:
- Login with admin account
- View complete system statistics
- Manage all flights and bookings
- View user management dashboard
- Access offers management

## How Seeding Works

The seeding automatically runs on application startup in `Program.cs`:

```csharp
// Apply pending migrations automatically and seed data
using (var scope = app.Services.CreateScope())
{
	var services = scope.ServiceProvider;
	var context = services.GetRequiredService<ApplicationDbContext>();
	context.Database.Migrate();

	// Seed professional data
	DataSeeder.SeedData(context);
	UserAndBookingSeeder.SeedUsersAndBookings(context);
}
```

### Safety Features:
- Seeding only runs if tables are empty
- Checks: `if (context.Flights.Any()) return;`
- No data is overwritten on subsequent runs
- Safe to restart application multiple times

## Files

- `Data/DataSeeder.cs` - Seeds flights, offers, and hero images
- `Data/UserAndBookingSeeder.cs` - Seeds users and bookings
- `Program.cs` - Calls seeders on startup

## Password Security

**Note:** This is for development/testing only. In production:
- Use proper password hashing
- Use secure password generation
- Don't hardcode credentials
- Use environment variables for sensitive data

## Recording Portfolio Video

When recording demonstrations:
1. **User Portal**: Login as sarah@gmail.com, Show bookings and profile
2. **Staff Portal**: Login as ahmed@gmail.com, Show operations and check-ins
3. **Admin Portal**: Login as admin@gmail.com, Show full dashboard

All data will be present and realistic!
