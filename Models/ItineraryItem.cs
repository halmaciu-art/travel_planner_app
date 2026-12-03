using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TripPlannerApp.Models;

public class ItineraryItem
{
    public int Id { get; set; }

    public int TripId { get; set; }

    public string? GooglePlaceId { get; set; }

    [Required]
    public string PlaceName { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = string.Empty;

    public DateTime PlannedDate { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal EstimatedCost { get; set; }
}
