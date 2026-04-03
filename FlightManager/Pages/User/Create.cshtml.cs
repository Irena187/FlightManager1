using FlightManager.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManager.Pages_User
{
    [Authorize(Roles = "Admin")]
    public class CreateModel : PageModel
    {
        private readonly FlightDbContext _context;

        public CreateModel(FlightDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Userr Userr { get; set; } = new Userr();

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

            _context.Users.Add(Userr);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}