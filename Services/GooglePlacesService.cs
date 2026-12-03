using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using TripPlannerApp.Models;

namespace TripPlannerApp.Services;

public class GooglePlacesService
{
    private const string SearchUrl = "https://places.googleapis.com/v1/places:searchText";
    private const string FieldMask =
        "places.id,places.displayName,places.formattedAddress,places.location,places.priceLevel,places.rating,places.types";

    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public GooglePlacesService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _apiKey = configuration["GoogleMaps:ApiKey"]
            ?? throw new InvalidOperationException("GoogleMaps:ApiKey is not configured.");

        if (string.IsNullOrWhiteSpace(_apiKey))
        {
            throw new InvalidOperationException("GoogleMaps:ApiKey is not configured.");
        }
    }

    public async Task<List<PlaceResultDto>> SearchPlacesAsync(string query, double? lat, double? lng)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            throw new ArgumentException("A search query is required.", nameof(query));
        }

        if (lat.HasValue != lng.HasValue)
        {
            throw new ArgumentException("Latitude and longitude must be supplied together.", nameof(lat));
        }

        if (lat.HasValue && (!double.IsFinite(lat.Value) || lat.Value < -90 || lat.Value > 90))
        {
            throw new ArgumentOutOfRangeException(nameof(lat));
        }

        if (lng.HasValue && (!double.IsFinite(lng.Value) || lng.Value < -180 || lng.Value > 180))
        {
            throw new ArgumentOutOfRangeException(nameof(lng));
        }

        object body = lat.HasValue && lng.HasValue
            ? new
            {
                textQuery = query,
                locationBias = new
                {
                    circle = new
                    {
                        center = new { latitude = lat.Value, longitude = lng.Value },
                        radius = 10000.0
                    }
                }
            }
            : new { textQuery = query };

        using var request = new HttpRequestMessage(HttpMethod.Post, SearchUrl);
        request.Headers.Add("X-Goog-Api-Key", _apiKey);
        request.Headers.Add("X-Goog-FieldMask", FieldMask);
        request.Content = JsonContent.Create(body);

        using var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<PlacesSearchResponse>()
            ?? throw new InvalidOperationException("Google Places returned an empty response.");

        return result.Places
            ?? throw new InvalidOperationException("Google Places returned an invalid places list.");
    }

    private sealed class PlacesSearchResponse
    {
        public PlacesSearchResponse()
        {
        }

        public List<PlaceResultDto>? Places { get; set; } = new();
    }
}
