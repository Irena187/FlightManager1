using FlightManager.Data.Models;
using FlightManager.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FlightManager.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly UserManager<Userr> _userManager;
        private readonly SignInManager<Userr> _signInManager;
        private readonly ILogger<RegisterModel> _logger;

        public RegisterModel(
            UserManager<Userr> userManager,
            SignInManager<Userr> signInManager,
            ILogger<RegisterModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public RegisterViewModel Input { get; set; }

        public string ReturnUrl { get; set; }

        // Roles available in the registration dropdown
        // Admin is intentionally excluded — assign Admin only via seeding or direct DB
        public List<string> AvailableRoles { get; set; }

        public void OnGet(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            AvailableRoles = new List<string> { "User" };
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            // Reload roles in case we return the page on error
            AvailableRoles = new List<string> { "User" };

            if (ModelState.IsValid)
            {
                var user = new Userr
                {
                    UserName    = Input.Email,
                    Email       = Input.Email,
                    FirstName   = Input.FirstName,
                    LastName    = Input.LastName,
                    NationalId  = Input.NationalId,
                    Address     = Input.Address,
                    PhoneNumber = Input.PhoneNumber
                };

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("New user created successfully.");

                    // Assign selected role (defaults to "User" if none selected)
                    var role = string.IsNullOrEmpty(Input.Role) ? "User" : Input.Role;
                    await _userManager.AddToRoleAsync(user, role);

                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return LocalRedirect(returnUrl);
                }

                // Show Identity errors (duplicate email, weak password, etc.)
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
            }

            return Page();
        }
    }
}
