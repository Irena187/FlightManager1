Flight Manager
A web application for managing flights and passenger reservations, built with ASP.NET Core Razor Pages and Entity Framework Core.

Table of Contents
Overview
Technologies
Project Structure
Features
Getting Started
Validation Rules

Overview
Flight Manager is a system that allows users to browse flights and make reservations without requiring authentication.
Passengers can book tickets for available flights, while administrators manage flights and passengers.

The system ensures that reservations are only made if there are available seats and sends a confirmation email upon successful booking.

Technologies
ASP.NET Core Razor Pages
Entity Framework Core
ASP.NET Core Identity
SQL Server (LocalDB)
Bootstrap 5

Project Structure
FlightManager/
├── FlightManager.Data/        # Data layer - models, DbContext, migrations
│   ├── Models/
│   │   ├── Flight.cs
│   │   ├── Passenger.cs
│   │   └── Userr.cs
│   └── FlightDbContext.cs
│
├── FlightManager.Pages/       # Presentation layer - Razor Pages
│   ├── Pages_Flight/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   │
│   ├── Pages_Passenger/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   │
│   └── Pages_User/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       ├── Details.cshtml
│       └── Delete.cshtml
│
└── wwwroot/                  # Static files (CSS, JS)

Features

Flight Management (Admin only)
- Full CRUD operations for flights
- Each flight contains:
  - Departure and arrival locations
  - Departure and arrival time
  - Aircraft type and ID
  - Pilot name
  - Available economy and business seats

Passenger Reservations
- Users can book a flight without logging in
- Each passenger selects a flight and ticket class (Economy or Business)
- The system checks seat availability before confirming reservation
- Seats are automatically reduced after successful booking
- Confirmation email is sent after successful reservation

User Management (Admin only)
- Manage system users
- Extended Identity user with additional fields:
  - First name, last name
  - National ID (EGN)
  - Address

Access Control
- Admin pages are protected with role-based authorization
- Passenger reservation is accessible without authentication

Getting Started

Prerequisites
.NET SDK
SQL Server LocalDB
Visual Studio

Installation

Clone the repository:
git clone https://github.com/Irena187/FlightManager1.git

Open the project in Visual Studio

Restore packages:
dotnet restore

Apply database migrations:
dotnet ef database update

Run the application:
dotnet run

Open your browser at:
https://localhost:5001

Validation Rules

Flight Validation
- All fields are required
- Arrival time must be after departure time
- Seats must be within valid ranges:
  - Economy: 0–1000
  - Business: 0–500

Passenger Validation
- First, middle and last name are required
- National ID (EGN) must be exactly 10 digits
- Phone number must be in valid Bulgarian format
- Ticket class must be either "Economy" or "Business"

Reservation Rules
- A passenger cannot be added if there are no available seats
- Available seats decrease after each reservation
- Overbooking is not allowed

Notes
- The system works without requiring user login for reservations
- Email confirmation is sent after successful booking
- Data validation is applied both on client and server side
