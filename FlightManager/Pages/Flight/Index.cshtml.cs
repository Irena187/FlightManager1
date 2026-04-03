using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FlightManager.Data.Models;
using FlightManager.Data.Models;

namespace FlightManager.Pages_Flight
{
    public class IndexModel : PageModel
    {
        private readonly FlightManager.Data.Models.FlightDbContext _context;

        public IndexModel(FlightManager.Data.Models.FlightDbContext context)
        {
            _context = context;
        }

        public IList<Flight> Flight { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Flight = await _context.Flights.ToListAsync();
        }
    }
}
