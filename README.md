# SkyLux Airline Booking System ✈️

![Home Page](screenshots/Home.png)

SkyLux Airline is a premium, Emirates-inspired web application for booking flights, managing aviation operations, and handling passenger check-ins. Built with ASP.NET Core MVC, this system provides dedicated portals for Passengers, Staff, and Administrators.

## 🚀 Features

### For Passengers (Public)
* **Search & Book:** Search for available flights by origin, destination, and date.
* **Premium UI:** A luxury interface inspired by top-tier airlines, featuring dynamic styling and smooth transitions.
* **Special Offers:** View and avail the latest deals and discounts on flights.
* **User Dashboard:** Register and Login to view booking history and manage flight details.

### For Administrators (Admin Panel)
* **Flight Management:** Initialize new flights, update schedules, manage inventory (seats), and set pricing.
* **Offers Management:** Add and update special offers with dynamic images.
* **Hero Image Control:** Control the landing page hero slider images directly from the dashboard.
* **User Management:** Change user roles (User, Staff, Admin) and maintain system security.
* **View Bookings & Revenue:** Monitor total active bookings, completed flights, and overall revenue.

### For Staff (Staff Portal)
* **Flight Tracking:** View today's scheduled flights and check their statuses.
* **Operations:** Update flight statuses (e.g., Scheduled, Delayed, Departed).
* **Passenger Verification:** Verify Passenger Name Records (PNR) and manage check-ins.
* **Manifests:** Download flight manifests as CSV files for boarding procedures.

## 💻 Tech Stack

* **Backend:** ASP.NET Core 8 MVC (C#)
* **Database:** Microsoft SQL Server with Entity Framework Core
* **Frontend:** HTML5, CSS3, Bootstrap 5, JavaScript, Vanilla CSS (Premium Theme)
* **Authentication:** ASP.NET Core Session-based custom authentication
* **Cloud Integration:** Cloudinary (for image uploads in Admin Panel)

## 📸 Screenshots

### Home Page
![Home](screenshots/Home.png)

### Flight Search & Bookings
![Flights](screenshots/Flights.png)

### Admin Dashboard
![Admin Dashboard](screenshots/Admin.png)

### Staff Portal
![Staff Portal](screenshots/Staff.png)

## 🛠️ How to Run Locally

1. **Clone the Repository**
   ```bash
   git clone https://github.com/yourusername/SkyLux-Airline-Booking-System.git
   cd SkyLux-Airline-Booking-System
   ```

2. **Database Setup**
   * Update the connection string in `appsettings.json` to point to your local SQL Server instance.
   * Apply Entity Framework Core migrations to create the database (the app runs `context.Database.Migrate()` on startup automatically).
   * *Optional:* You can use the provided `seed_flights.sql` script in SQL Server Management Studio to instantly seed 20 realistic flights into your database.

3. **Cloudinary Setup (For Images)**
   * Add your Cloudinary API keys to `appsettings.json` (required for Admin Hero Images and Offers):
     ```json
     "CloudinarySettings": {
       "CloudName": "YOUR_CLOUD_NAME",
       "ApiKey": "YOUR_API_KEY",
       "ApiSecret": "YOUR_API_SECRET"
     }
     ```

4. **Run the Application**
   ```bash
   dotnet run
   ```
   Open your browser and navigate to `https://localhost:5172` (or the port specified in your console).

## 📄 License
This project is open-source and available under the [MIT License](LICENSE).
