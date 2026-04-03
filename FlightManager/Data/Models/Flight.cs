using System.ComponentModel.DataAnnotations;

public partial class Flight : IValidatableObject
{
    public int Id { get; set; }

    [Required]
    [StringLength(45)]
    public string? DepartureLocation { get; set; }

    [Required]
    [StringLength(45)]
    public string? ArrivalLocation { get; set; }

    [Required]
    public DateTime? DepartureTime { get; set; }

    [Required]
    public DateTime? ArrivalTime { get; set; }

    [Required]
    [StringLength(45)]
    public string? AircraftType { get; set; }

    [Required]
    [StringLength(45)]
    public string? AircraftId { get; set; }

    [Required]
    [StringLength(45)]
    public string? PilotName { get; set; }

    [Range(0, 1000)]
    public int? AvailableEconomySeats { get; set; }

    [Range(0, 500)]
    public int? AvailableBusinessSeats { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DepartureTime.HasValue && ArrivalTime.HasValue)
        {
            if (ArrivalTime <= DepartureTime)
            {
                yield return new ValidationResult(
                    "Arrival time must be after departure time.",
                    new[] { nameof(ArrivalTime) }
                );
            }
        }
    }
    public bool HasAvailableSeats(int requestedSeats, string seatType)
    {
        if (seatType == "Economy")
        {
            return AvailableEconomySeats >= requestedSeats;
        }
        else if (seatType == "Business")
        {
            return AvailableBusinessSeats >= requestedSeats;
        }

        return false;
    }
}