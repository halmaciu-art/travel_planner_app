using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TripPlannerApp.Data;
using TripPlannerApp.Services;

namespace TripPlannerApp.Controllers;

public class ReportsController : Controller
{
    private readonly AppDbContext _db;
    private readonly ReportGeneratorService _reportGenerator;

    public ReportsController(AppDbContext db, ReportGeneratorService reportGenerator)
    {
        _db = db;
        _reportGenerator = reportGenerator;
    }

    [HttpGet("Reports/TripPdf/{id}")]
    public async Task<IActionResult> TripPdf(int id)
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

        var pdfBytes = _reportGenerator.GenerateTripPdf(trip);
        return File(pdfBytes, "application/pdf", $"Trip_Report_{trip.Destination}_{trip.StartDate:yyyyMMdd}.pdf");
    }
}
