using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightManager.Data.Models;

namespace FlightManager.Pages_Passenger
{
    public class IndexModel : PageModel
    {
        private readonly FlightDbContext _context;

        public IndexModel(FlightDbContext context)
        {
            _context = context;
        }

        public IList<Passenger> Passenger { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Passenger = await _context.Passengers.ToListAsync();
        }
    }
}