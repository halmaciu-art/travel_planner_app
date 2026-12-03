using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApp.Data;
using TripPlannerApp.Models;

namespace TripPlannerApp.Controllers;

public class TripsController : Controller
{
    private readonly AppDbContext _db;

    public TripsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var trips = await _db.Trips
            .AsNoTracking()
            .Include(trip => trip.HotelSelection)
            .Include(trip => trip.CarRental)
            .Include(trip => trip.ItineraryItems)
            .ToListAsync();

        return View(trips);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTripDto? dto)
    {
        if (dto?.Trip is null || dto.HotelSelection is null || dto.ItineraryItems is null)
        {
            ModelState.AddModelError("", "Trip, hotel selection, and itinerary items are required.");
        }
        else
        {
            for (var i = 0; i < dto.ItineraryItems.Count; i++)
            {
                if (dto.ItineraryItems[i] is null)
                {
                    ModelState.AddModelError($"ItineraryItems[{i}]", "An itinerary item cannot be null.");
                }
            }
        }

        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var tripInput = dto!.Trip!;
        var hotelInput = dto.HotelSelection!;
        var trip = new Trip
        {
            Destination = tripInput.Destination!,
            StartDate = tripInput.StartDate!.Value,
            EndDate = tripInput.EndDate!.Value,
            Currency = tripInput.Currency!,
            HotelSelection = new HotelSelection
            {
                GooglePlaceId = hotelInput.GooglePlaceId!,
                Name = hotelInput.Name!,
                Address = hotelInput.Address!,
                PriceLevel = hotelInput.PriceLevel,
                NightlyRate = hotelInput.NightlyRate!.Value,
                Nights = hotelInput.Nights!.Value
            },
            CarRental = dto.CarRental is null ? null : new CarRental
            {
                AgencyName = dto.CarRental.AgencyName!,
                VehicleCategory = dto.CarRental.VehicleCategory!,
                DailyRate = dto.CarRental.DailyRate!.Value,
                RentalDays = dto.CarRental.RentalDays!.Value
            },
            ItineraryItems = dto.ItineraryItems!.Select(item => new ItineraryItem
            {
                GooglePlaceId = item!.GooglePlaceId,
                PlaceName = item.PlaceName!,
                Category = item.Category!,
                PlannedDate = item.PlannedDate!.Value,
                EstimatedCost = item.EstimatedCost!.Value
            }).ToList()
        };

        try
        {
            _ = trip.TotalCost;
        }
        catch (OverflowException)
        {
            ModelState.AddModelError("", "The total trip cost is too large.");
            return ValidationProblem(ModelState);
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();

        var redirectUrl = Url.Action(nameof(Details), "Trips", new { id = trip.Id })
            ?? throw new InvalidOperationException("Could not generate the trip details URL.");
        await transaction.CommitAsync();

        return Ok(new { redirectUrl });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var trip = await _db.Trips
            .AsNoTracking()
            .Include(item => item.HotelSelection)
            .Include(item => item.CarRental)
            .Include(item => item.ItineraryItems)
            .SingleOrDefaultAsync(item => item.Id == id);

        if (trip is null)
        {
            return NotFound();
        }

        return View(trip);
    }
}
