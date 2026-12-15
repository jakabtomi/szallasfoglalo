using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Review> Reviews => Set<Review>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---- RoomType ----
        modelBuilder.Entity<RoomType>(entity =>
        {
            entity.Property(r => r.Name).IsRequired().HasMaxLength(50);
            entity.HasIndex(r => r.Name).IsUnique();
            entity.Property(r => r.Description).HasMaxLength(500);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_RoomType_Capacity", "Capacity >= 1 AND Capacity <= 10");
                t.HasCheckConstraint("CK_RoomType_Price", "PricePerNight > 0");
            });
        });

        // ---- Room ----
        modelBuilder.Entity<Room>(entity =>
        {
            entity.Property(r => r.Number).IsRequired().HasMaxLength(10);
            entity.HasIndex(r => r.Number).IsUnique();

            // Szobatípus nem törölhető, ha van hozzá szoba
            entity.HasOne(r => r.RoomType)
                  .WithMany(t => t.Rooms)
                  .HasForeignKey(r => r.RoomTypeId)
                  .OnDelete(DeleteBehavior.Restrict);
        });

        // ---- Guest ----
        modelBuilder.Entity<Guest>(entity =>
        {
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Email).IsRequired().HasMaxLength(200);
            entity.HasIndex(g => g.Email).IsUnique();
            entity.Property(g => g.Phone).HasMaxLength(30);
        });

        // ---- Booking ----
        modelBuilder.Entity<Booking>(entity =>
        {
            // Az állapotot szövegként tároljuk, így olvashatóbb az adatbázisban
            entity.Property(b => b.Status).HasConversion<string>().HasMaxLength(20);

            // Szoba és vendég nem törölhető, ha van hozzá foglalás
            entity.HasOne(b => b.Room)
                  .WithMany(r => r.Bookings)
                  .HasForeignKey(b => b.RoomId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Guest)
                  .WithMany(g => g.Bookings)
                  .HasForeignKey(b => b.GuestId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Booking_Dates", "CheckOut > CheckIn");
                t.HasCheckConstraint("CK_Booking_Guests", "NumberOfGuests >= 1");
                t.HasCheckConstraint("CK_Booking_TotalPrice", "TotalPrice >= 0");
            });
        });

        // ---- Review ----
        modelBuilder.Entity<Review>(entity =>
        {
            entity.Property(r => r.Comment).HasMaxLength(1000);

            // Egy foglaláshoz legfeljebb egy értékelés (egy-az-egyhez kapcsolat, egyedi BookingId)
            entity.HasOne(r => r.Booking)
                  .WithOne(b => b.Review)
                  .HasForeignKey<Review>(r => r.BookingId)
                  .OnDelete(DeleteBehavior.Cascade);

            entity.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Review_Rating", "Rating >= 1 AND Rating <= 5");
            });
        });
    }
}