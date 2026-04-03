using FlightManager.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace FlightManager.Pages_User
{
    [Authorize(Roles = "Admin")]
    public class IndexModel : PageModel
    {
        private readonly FlightDbContext _context;

        public IndexModel(FlightDbContext context)
        {
            _context = context;
        }

        public IList<Userr> Users { get; set; } = new List<Userr>();

        public async Task OnGetAsync()
        {
            Users = await _context.Users.ToListAsync();
        }
    }
}