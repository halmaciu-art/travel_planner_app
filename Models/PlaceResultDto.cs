using System.Collections.Generic;

namespace TripPlannerApp.Models;

public class PlaceResultDto
{
    public string? Id { get; set; }
    public PlaceDisplayNameDto? DisplayName { get; set; }
    public string? FormattedAddress { get; set; }
    public PlaceLocationDto? Location { get; set; }
    public string? PriceLevel { get; set; }
    public double? Rating { get; set; }
    public List<string> Types { get; set; } = new();
}

public class PlaceDisplayNameDto
{
    public string? Text { get; set; }
    public string? LanguageCode { get; set; }
}

public class PlaceLocationDto
{
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
