using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlannerApp.Models;

public class HotelSelection
{
    public int Id { get; set; }

    public int TripId { get; set; }

    [Required]
    public string GooglePlaceId { get; set; } = string.Empty;

    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Address { get; set; } = string.Empty;

    public string? PriceLevel { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal NightlyRate { get; set; }

    public int Nights { get; set; }

    [NotMapped]
    public decimal TotalHotelCost => NightlyRate * Nights;
}
