using System.ComponentModel.DataAnnotations;
/// <summary>
/// The Passenger class represents a passenger model containing personal details such as names, national ID, phone number, nationality, and ticket class.
/// It uses data validation to ensure all required fields are filled, the national ID is exactly 10 digits, the phone number follows a valid format,
/// and the ticket class is either Economy or Business.
/// </summary>
public partial class Passenger
{
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string? FirstName { get; set; }

    [Required]
    [StringLength(45)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(45)]
    public string? LastName { get; set; }

    [Required]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "EGN must be exactly 10 digits.")]
    [StringLength(10, MinimumLength = 10)]
    public string? NationalId { get; set; }

    [Required]
    [RegularExpression(@"^(\+359|0)[0-9]{8,9}$")]
    public string? PhoneNumber { get; set; }

    [Required]
    [StringLength(45)]
    public string? Nationality { get; set; }

    [Required]
    [RegularExpression(@"^(Economy|Business)$")]
    public string? TicketClass { get; set; }
}