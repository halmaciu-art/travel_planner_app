# Travel Planner

An ASP.NET Core MVC travel planner with SQLite, Google Maps, and PDF reports.
A separate React and TypeScript Vite starter remains in the repository.

## Project page

The static landing page lives in `docs/`. To publish it, set the repository's
**Settings > Pages > Build and deployment > Source** to **GitHub Actions**, then
push to `main` or run the **Deploy project page** workflow. The page is an
introduction, not a hosted version of the ASP.NET Core application.

## Getting started

Install the .NET 10 SDK, then run:

```sh
dotnet restore
dotnet run
```

Open `/Trips/Create` at the local address printed by the server. Configure both
Google Maps keys as described below to enable map search.

The separate Vite starter requires Node.js 20.19+ within the 20.x series, or
22.12+ (including npm):

```sh
npm install
npm run dev
```

Open the local URL printed by Vite. On Windows PowerShell, use `npm.cmd` in
place of `npm` if script execution is disabled.

## Commands

- `npm run dev` starts the development server.
- `npm run build` type-checks and builds the app into `dist`.
- `npm run lint` checks the source with Oxlint.
- `npm run preview` serves the production build locally.

Environment files are ignored by Git; `.env.example` can be committed as a
template. Vite exposes `VITE_` variables to browser code, so do not put secrets
in them.

## ASP.NET Core work in progress

The SQLite connection string in `appsettings.json` creates `tripplanner.db`
locally. Startup uses `EnsureCreated`, which does not apply schema changes to
an existing database; migrations will be needed as the model evolves.

The Places service reads `GoogleMaps:ApiKey` from configuration. Keep the key
out of source control; use .NET user secrets or an environment variable
(`GoogleMaps__ApiKey`) for local development. Enable Places API (New) and
restrict the key appropriately. Search coordinates are optional, but must be
supplied together; they bias results toward a 10 km circle.

`GET /api/maps/search?query=museum&lat=48.86&lng=2.35` returns Places search
results. `GET /api/maps/config` returns `{ "browserKey": "..." }` using the
separate `GoogleMaps:BrowserKey` configuration value. This browser key is public:
restrict it by website referrer and to the Maps JavaScript API in Google Cloud.
Do not use the server-side Places key as the browser key. Set the browser key
locally with the `GoogleMaps__BrowserKey` environment variable and restart the
server after changing either key.

The requested field mask includes `priceLevel` and `rating`, which Google
currently classifies under the Text Search Enterprise SKU. Check Google's
[billing documentation](https://developers.google.com/maps/documentation/places/web-service/text-search#fieldmask)
before making requests.

## Saving trips

`POST /Trips/Create` accepts JSON in this shape and returns
`{ "redirectUrl": "/Trips/Details/1" }` on success:

```json
{
  "trip": {
    "destination": "Paris",
    "startDate": "2027-05-01",
    "endDate": "2027-05-03",
    "currency": "EUR"
  },
  "hotelSelection": {
    "googlePlaceId": "example-place-id",
    "name": "Example Hotel",
    "address": "Paris",
    "priceLevel": null,
    "nightlyRate": 100,
    "nights": 2
  },
  "carRental": null,
  "itineraryItems": [
    {
      "googlePlaceId": null,
      "placeName": "Museum",
      "category": "Attraction",
      "plannedDate": "2027-05-02",
      "estimatedCost": 20
    }
  ]
}
```

The hotel and itinerary array are required; the array may be empty and the car
rental may be omitted. Currency defaults to EUR when omitted. If supplied, a
car rental needs `agencyName`, `vehicleCategory`, `dailyRate`, and `rentalDays`.
Rates, costs, and counts must be non-negative, and the end date cannot precede
the start date. Invalid payloads return HTTP 400 with validation details.
The trip builder is available at `/Trips/Create`. After configuring the Maps
keys, select a search category, search for a destination,
and click markers to assign a hotel, car agency, or itinerary place. Rental days
initially follow trip nights until edited; itinerary dates initially use the
trip start date and can be changed. Rates are entered manually in EUR.
The trip details page links to `GET /Reports/TripPdf/{id}` to download a PDF.
The trip index view has not been added yet. The PDF generator selects the
QuestPDF Community license; confirm eligibility under the
[QuestPDF license terms](https://www.questpdf.com/pricing.html) before use.
