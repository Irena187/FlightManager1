Flight Manager

Overview
--------
Flight Manager is a web application built with ASP.NET Core Razor Pages for managing flights and passengers. 
It allows administrators to create, edit, view, and delete flights, as well as add passengers while ensuring seat availability.  

The system includes data validation for all entities to prevent invalid inputs and overbooking.

Features
--------
Flight Management
- Add, edit, view, and delete flights.
- Track departure and arrival locations, times, aircraft type, aircraft ID, pilot, and available seats.
- Automatic seat availability check before booking passengers.

Passenger Management
- Add passengers to a flight.
- Validate passenger data:  
  - First name, middle name, last name, nationality  
  - National ID (EGN, exactly 10 digits)  
  - Phone number (Bulgarian format)  
  - Ticket class (Economy or Business)  
- Prevent overbooking by checking flight capacity.

Validation & Data Safety
- Flight departure and arrival times must be valid (arrival after departure).  
- Seats cannot go below zero.  
- Ticket classes restricted to “Economy” or “Business”.

Project Structure
-----------------
FlightManager/
│
├─ Pages/
│  ├─ Flight/
│  │  ├─ Index.cshtml       // List all flights
│  │  ├─ Create.cshtml      // Add new flight
│  │  ├─ Edit.cshtml        // Edit flight
│  │  ├─ Details.cshtml     // View flight details
│  │  └─ Delete.cshtml      // Delete flight
│  │
│  ├─ Passenger/
│  │  ├─ Index.cshtml       // List all passengers
│  │  ├─ Create.cshtml      // Add new passenger
│  │  ├─ Edit.cshtml        // Edit passenger
│  │  ├─ Details.cshtml     // View passenger details
│  │  └─ Delete.cshtml      // Delete passenger
│  │
│  └─ Shared/
│     └─ _Layout.cshtml
│
├─ Data/
│  ├─ Models/
│  │  ├─ Flight.cs
│  │  ├─ Passenger.cs
│  │  └─ FlightDbContext.cs
│  └─ Migrations/
│
└─ wwwroot/                 // CSS, JS, images

Database
--------
- Flight table:
  - Id, DepartureLocation, ArrivalLocation
  - DepartureTime, ArrivalTime
  - AircraftType, AircraftId
  - PilotName
  - AvailableEconomySeats, AvailableBusinessSeats

- Passenger table:
  - Id, FirstName, MiddleName, LastName
  - NationalId, PhoneNumber, Nationality
  - TicketClass, FlightId (foreign key)

Technologies Used
-----------------
- ASP.NET Core Razor Pages
- Entity Framework Core (Code First)
- C# 12
- Bootstrap 5 (for styling)
- Data Annotations for validation

Installation
------------
1. Clone the repository:
   git clone https://github.com/yourusername/FlightManager.git

2. Open in Visual Studio 2022 or later.

3. Restore NuGet packages:
   dotnet restore

4. Update the database:
   dotnet ef database update

5. Run the project:
   dotnet run

6. Open in your browser:
   https://localhost:5001

Usage
-----
- Navigate to Flights to manage flights.
- Navigate to Passengers to add passengers to flights.
- Seat availability is automatically enforced.
- Admin authorization is required to create or edit flights.

Notes
-----
- Make sure FlightDbContext connection string in appsettings.json is correctly set for your local SQL Server or SQLite database.
- Validation is applied both on the frontend and backend for secure data integrity.

Future Improvements
-------------------
- Implement email notifications for new bookings.
- Add passenger check-in and boarding management.
- Generate reports for flight occupancy and passenger lists.
