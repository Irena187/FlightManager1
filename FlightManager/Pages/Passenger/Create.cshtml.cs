using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FlightManager.Data.Models;

namespace FlightManager.Pages_Passenger
{
    public class CreateModel : PageModel
    {
        private readonly FlightDbContext _context;

        public CreateModel(FlightDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Passenger Passenger { get; set; } = default!;

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Passengers.Add(Passenger);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}