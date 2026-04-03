using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
///<summary>
///The Userr class extends the default ASP.NET Identity user by adding extra fields such as first name, last name, national ID, and address.
///It also includes validation rules to ensure required fields are filled and the national ID is exactly 10 digits.
///</summary>
namespace FlightManager.Data.Models
{
    public partial class Userr : IdentityUser
    {

        [Required]
        [StringLength(45, MinimumLength = 2)]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(45, MinimumLength = 2)]
        public string? LastName { get; set; }

        [Required]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "EGN must be exactly 10 digits.")]
        [StringLength(10, MinimumLength = 10)]
        public string? NationalId { get; set; }

        [StringLength(45)]
        public string? Address { get; set; }

    }
}