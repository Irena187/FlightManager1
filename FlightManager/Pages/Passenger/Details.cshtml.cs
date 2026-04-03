using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightManager.Data.Models;

namespace FlightManager.Pages_Passenger
{
    public class DetailsModel : PageModel
    {
        private readonly FlightDbContext _context;

        public DetailsModel(FlightDbContext context)
        {
            _context = context;
        }

        public Passenger Passenger { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var passenger = await _context.Passengers.FirstOrDefaultAsync(m => m.Id == id);

            if (passenger == null)
            {
                return NotFound();
            }

            Passenger = passenger;
            return Page();
        }
    }
}