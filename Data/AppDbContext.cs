using Microsoft.EntityFrameworkCore;
using TripPlannerApp.Models;

namespace TripPlannerApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<HotelSelection> HotelSelections => Set<HotelSelection>();
    public DbSet<CarRental> CarRentals => Set<CarRental>();
    public DbSet<ItineraryItem> ItineraryItems => Set<ItineraryItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Trip>()
            .HasOne(trip => trip.HotelSelection)
            .WithOne()
            .HasForeignKey<HotelSelection>(hotel => hotel.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Trip>()
            .HasOne(trip => trip.CarRental)
            .WithOne()
            .HasForeignKey<CarRental>(car => car.TripId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Trip>()
            .HasMany(trip => trip.ItineraryItems)
            .WithOne()
            .HasForeignKey(item => item.TripId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
