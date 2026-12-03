using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;

namespace TripPlannerApp.Models;

public class Trip
{
    public int Id { get; set; }

    [Required]
    public string Destination { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [Required]
    public string Currency { get; set; } = "EUR";

    public HotelSelection HotelSelection { get; set; } = null!;

    public CarRental? CarRental { get; set; }

    public List<ItineraryItem> ItineraryItems { get; set; } = new();

    [NotMapped]
    public decimal TotalCost =>
        (HotelSelection?.TotalHotelCost ?? 0m) +
        (CarRental?.TotalCarCost ?? 0m) +
        ItineraryItems.Sum(item => item.EstimatedCost);
}
