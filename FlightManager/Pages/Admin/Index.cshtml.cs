using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightManager.Data.Models;

namespace FlightManager.Pages_Admin
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly FlightDbContext _context;

        public IndexModel(FlightDbContext context)
        {
            _context = context;
        }

        public int TotalUsers { get; set; }
        public int TotalFlights { get; set; }
        public int TotalPassengers { get; set; }

        public async Task OnGetAsync()
        {
            TotalUsers = await _context.Users.CountAsync();
            TotalFlights = await _context.Flights.CountAsync();
            TotalPassengers = await _context.Passengers.CountAsync();
        }
    }
}