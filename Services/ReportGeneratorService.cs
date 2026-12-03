using System;
using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TripPlannerApp.Models;

namespace TripPlannerApp.Services;

public class ReportGeneratorService
{
    static ReportGeneratorService()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] GenerateTripPdf(Trip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);

        var generatedAt = DateTime.Now;
        var hotelTotal = trip.HotelSelection?.TotalHotelCost ?? 0m;
        var carTotal = trip.CarRental?.TotalCarCost ?? 0m;
        var activitiesTotal = trip.ItineraryItems.Sum(item => item.EstimatedCost);
        var itinerary = trip.ItineraryItems.OrderBy(item => item.PlannedDate).ToList();

        string Money(decimal amount) => $"{trip.Currency} {amount:N2}";

        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(36);
                page.DefaultTextStyle(style => style.FontSize(10));

                page.Header().Column(header =>
                {
                    header.Item().Text($"Trip report: {trip.Destination}").FontSize(20).SemiBold();
                    header.Item().Text(
                        $"Travel dates: {trip.StartDate:dd MMM yyyy} - {trip.EndDate:dd MMM yyyy}");
                    header.Item().Text($"Generated: {generatedAt:dd MMM yyyy}");
                });

                page.Content().PaddingVertical(18).Column(content =>
                {
                    content.Spacing(16);

                    content.Item().Border(1).BorderColor(Colors.Grey.Lighten2)
                        .Background(Colors.Grey.Lighten4).Padding(12).Column(summary =>
                        {
                            summary.Spacing(4);
                            summary.Item().Text("Cost summary").FontSize(14).SemiBold();
                            summary.Item().Text($"Hotel: {Money(hotelTotal)}");
                            summary.Item().Text($"Car rental: {Money(carTotal)}");
                            summary.Item().Text($"Activities: {Money(activitiesTotal)}");
                            summary.Item().Text($"Grand total: {Money(trip.TotalCost)}").SemiBold();
                        });

                    content.Item().Text("Accommodation").FontSize(14).SemiBold();
                    if (trip.HotelSelection is { } hotel)
                    {
                        var rows = new List<(string Label, string Value)>
                        {
                            ("Hotel", hotel.Name),
                            ("Address", hotel.Address),
                            ("Nightly rate", Money(hotel.NightlyRate)),
                            ("Nights", hotel.Nights.ToString()),
                            ("Hotel subtotal", Money(hotelTotal))
                        };

                        if (!string.IsNullOrWhiteSpace(hotel.PriceLevel))
                        {
                            rows.Insert(2, ("Price level", hotel.PriceLevel));
                        }

                        content.Item().Element(container => ComposeDetailsTable(container, rows));
                    }
                    else
                    {
                        content.Item().Text("No accommodation selected.");
                    }

                    if (trip.CarRental is { } car)
                    {
                        content.Item().Text("Car rental").FontSize(14).SemiBold();
                        var rows = new List<(string Label, string Value)>
                        {
                            ("Agency", car.AgencyName),
                            ("Vehicle category", car.VehicleCategory),
                            ("Daily rate", Money(car.DailyRate)),
                            ("Rental days", car.RentalDays.ToString()),
                            ("Car rental subtotal", Money(carTotal))
                        };
                        content.Item().Element(container => ComposeDetailsTable(container, rows));
                    }

                    content.Item().Text("Itinerary").FontSize(14).SemiBold();
                    if (itinerary.Count == 0)
                    {
                        content.Item().Text("No itinerary items added.");
                    }
                    else
                    {
                        content.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.ConstantColumn(80);
                                columns.RelativeColumn(3);
                                columns.RelativeColumn(2);
                                columns.RelativeColumn(2);
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(HeaderCell).Text("Date").SemiBold();
                                header.Cell().Element(HeaderCell).Text("Place").SemiBold();
                                header.Cell().Element(HeaderCell).Text("Category").SemiBold();
                                header.Cell().Element(HeaderCell).AlignRight().Text("Cost").SemiBold();
                            });

                            foreach (var item in itinerary)
                            {
                                table.Cell().Element(BodyCell).Text(item.PlannedDate.ToString("dd MMM yyyy"));
                                table.Cell().Element(BodyCell).Text(item.PlaceName);
                                table.Cell().Element(BodyCell).Text(item.Category);
                                table.Cell().Element(BodyCell).AlignRight().Text(Money(item.EstimatedCost));
                            }
                        });
                    }
                });

                page.Footer().AlignCenter().Text(footer =>
                {
                    footer.Span("Page ");
                    footer.CurrentPageNumber();
                    footer.Span(" of ");
                    footer.TotalPages();
                });
            });
        }).GeneratePdf();
    }

    private static void ComposeDetailsTable(
        IContainer container,
        IEnumerable<(string Label, string Value)> rows)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(1);
                columns.RelativeColumn(2);
            });

            foreach (var (label, value) in rows)
            {
                table.Cell().Element(BodyCell).Text(label).SemiBold();
                table.Cell().Element(BodyCell).Text(value);
            }
        });
    }

    private static IContainer HeaderCell(IContainer container) =>
        container.Background(Colors.Grey.Lighten3).Padding(5);

    private static IContainer BodyCell(IContainer container) =>
        container.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
}
