using System.ComponentModel.DataAnnotations;
/// <summary>
///The Flight class represents a flight model containing information such as locations, times, aircraft, pilot, and available seats.
///It uses data validation (Data Annotations) to ensure required fields are filled in and values stay within valid ranges.
/// </summary>
public partial class Flight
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
}