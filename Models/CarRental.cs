using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlannerApp.Models;

public class CarRental
{
    public int Id { get; set; }

    public int TripId { get; set; }

    [Required]
    public string AgencyName { get; set; } = string.Empty;

    [Required]
    public string VehicleCategory { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal DailyRate { get; set; }

    public int RentalDays { get; set; }

    [NotMapped]
    public decimal TotalCarCost => DailyRate * RentalDays;
}
