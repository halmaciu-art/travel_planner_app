using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TripPlannerApp.Models;

public class CreateTripDto
{
    [Required]
    public TripInputDto? Trip { get; set; }

    [Required]
    public HotelSelectionInputDto? HotelSelection { get; set; }

    public CarRentalInputDto? CarRental { get; set; }

    [Required]
    public List<ItineraryItemInputDto?>? ItineraryItems { get; set; }
}

public class TripInputDto : IValidatableObject
{
    [Required]
    public string? Destination { get; set; }

    [Required]
    public DateTime? StartDate { get; set; }

    [Required]
    public DateTime? EndDate { get; set; }

    [Required]
    public string? Currency { get; set; } = "EUR";

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value < StartDate.Value)
        {
            yield return new ValidationResult(
                "End date must be on or after the start date.",
                new[] { nameof(EndDate) });
        }
    }
}

public class HotelSelectionInputDto
{
    [Required]
    public string? GooglePlaceId { get; set; }

    [Required]
    public string? Name { get; set; }

    [Required]
    public string? Address { get; set; }

    public string? PriceLevel { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? NightlyRate { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? Nights { get; set; }
}

public class CarRentalInputDto
{
    [Required]
    public string? AgencyName { get; set; }

    [Required]
    public string? VehicleCategory { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? DailyRate { get; set; }

    [Required]
    [Range(0, int.MaxValue)]
    public int? RentalDays { get; set; }
}

public class ItineraryItemInputDto
{
    public string? GooglePlaceId { get; set; }

    [Required]
    public string? PlaceName { get; set; }

    [Required]
    public string? Category { get; set; }

    [Required]
    public DateTime? PlannedDate { get; set; }

    [Required]
    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? EstimatedCost { get; set; }
}
