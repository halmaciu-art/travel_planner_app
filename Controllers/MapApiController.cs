using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using TripPlannerApp.Models;
using TripPlannerApp.Services;

namespace TripPlannerApp.Controllers;

[ApiController]
[Route("api/maps")]
public class MapApiController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public MapApiController(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<PlaceResultDto>>> Search(
        [FromQuery] string query,
        [FromQuery] double? lat,
        [FromQuery] double? lng,
        [FromServices] GooglePlacesService placesService)
    {
        try
        {
            return Ok(await placesService.SearchPlacesAsync(query, lat, lng));
        }
        catch (ArgumentException ex) when (ex.ParamName is "query" or "lat" or "lng")
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("config")]
    public IActionResult Config()
    {
        var browserKey = _configuration["GoogleMaps:BrowserKey"];
        if (string.IsNullOrWhiteSpace(browserKey))
        {
            return Problem("Google Maps browser key is not configured.", statusCode: 500);
        }

        return Ok(new { browserKey });
    }
}
