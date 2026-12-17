using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Data;

public static class SeedData
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RoomType>().HasData(
            new RoomType { Id = 1, Name = "Egyágyas", Capacity = 1, PricePerNight = 12000, Description = "Kisebb szoba egy főre." },
             new RoomType { Id = 2, Name = "Kétágyas", Capacity = 2, PricePerNight = 18000, Description = "Kényelmes szoba két főre." },
            new RoomType  { Id = 3, Name = "Családi", Capacity = 4, PricePerNight = 28000, Description = "Nagyobb szoba családoknak." },
            new RoomType { Id = 4, Name = "Apartman", Capacity = 6, PricePerNight = 40000, Description = "Különálló hálóval és nappalival." }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { Id = 1, Number = "101", Floor = 1, RoomTypeId = 1, IsActive = true },
             new Room { Id = 2, Number = "102", Floor = 1, RoomTypeId = 1, IsActive = true },
            new Room { Id = 3, Number = "103", Floor = 1, RoomTypeId = 2, IsActive = true },
            new Room { Id = 4, Number = "201", Floor = 2, RoomTypeId = 2, IsActive = true },
             new Room { Id = 5, Number = "202", Floor = 2, RoomTypeId = 2, IsActive = true },
            new Room { Id = 6, Number = "203", Floor = 2, RoomTypeId = 3, IsActive = true },
            new Room { Id = 7, Number = "301", Floor = 3, RoomTypeId = 3, IsActive = false },  
            new Room { Id = 8, Number = "302", Floor = 3, RoomTypeId = 4, IsActive = true }
        );
        modelBuilder.Entity<Guest>().HasData(
            new Guest { Id = 1, Name = "Kovács Anna", Email = "anna.kovacs@example.com", Phone = "+36301234567", RegisteredAt = new DateTime(2026, 1, 15, 10, 0, 0) },
            new Guest { Id = 2, Name = "Nagy Péter", Email = "peter.nagy@example.com", Phone = "+36209876543", RegisteredAt = new DateTime(2026, 2, 3, 14, 30, 0) },
             new Guest { Id = 3, Name = "Szabó Eszter", Email = "eszter.szabo@example.com", Phone = null, RegisteredAt = new DateTime(2026, 3, 20, 9, 15, 0) },
            new Guest { Id = 4, Name = "Tóth Gábor", Email = "gabor.toth@example.com", Phone = "+36701112233", RegisteredAt = new DateTime(2026, 5, 11, 16, 45, 0) },
            new Guest { Id = 5, Name = "Horváth Lilla", Email = "lilla.horvath@example.com", Phone = null, RegisteredAt = new DateTime(2026, 9, 2, 11, 0, 0) }
        );

        modelBuilder.Entity<Booking>().HasData(
            new Booking { Id = 1, GuestId = 1, RoomId = 1, CheckIn = new DateOnly(2026, 6, 10), CheckOut = new DateOnly(2026, 6, 13), NumberOfGuests = 1, Status = BookingStatus.CheckedOut, TotalPrice = 36000, CreatedAt = new DateTime(2026, 5, 20, 12, 0, 0) },
            new Booking { Id = 2, GuestId = 2, RoomId = 3, CheckIn = new DateOnly(2026, 7, 1), CheckOut = new DateOnly(2026, 7, 5), NumberOfGuests = 2, Status = BookingStatus.CheckedOut, TotalPrice = 72000, CreatedAt = new DateTime(2026, 6, 10, 9, 0, 0) },
            new Booking { Id = 3, GuestId = 3, RoomId = 6, CheckIn = new DateOnly(2026, 7, 15), CheckOut = new DateOnly(2026, 7, 20), NumberOfGuests = 4, Status = BookingStatus.CheckedOut, TotalPrice = 140000, CreatedAt = new DateTime(2026, 6, 25, 18, 20, 0) },
              new Booking { Id = 4, GuestId = 1, RoomId = 4, CheckIn = new DateOnly(2026, 8, 5), CheckOut = new DateOnly(2026, 8, 8), NumberOfGuests = 2, Status = BookingStatus.CheckedOut, TotalPrice = 54000, CreatedAt = new DateTime(2026, 7, 10, 8, 30, 0) },
            new Booking { Id = 5, GuestId = 4, RoomId = 8, CheckIn = new DateOnly(2026, 9, 10), CheckOut = new DateOnly(2026, 9, 14), NumberOfGuests = 5, Status = BookingStatus.CheckedOut, TotalPrice = 160000, CreatedAt = new DateTime(2026, 8, 15, 13, 10, 0) },
             new Booking { Id = 6, GuestId = 2, RoomId = 2, CheckIn = new DateOnly(2026, 10, 2), CheckOut = new DateOnly(2026, 10, 4), NumberOfGuests = 1, Status = BookingStatus.Cancelled, TotalPrice = 24000, CreatedAt = new DateTime(2026, 9, 20, 10, 0, 0) },
            new Booking { Id = 7, GuestId = 5, RoomId = 5, CheckIn = new DateOnly(2026, 12, 12), CheckOut = new DateOnly(2026, 12, 16), NumberOfGuests = 2, Status = BookingStatus.CheckedIn, TotalPrice = 72000, CreatedAt = new DateTime(2026, 11, 30, 15, 0, 0) },
             new Booking { Id = 8, GuestId = 3, RoomId = 3, CheckIn = new DateOnly(2026, 12, 28), CheckOut = new DateOnly(2027, 1, 2), NumberOfGuests = 2, Status = BookingStatus.Confirmed, TotalPrice = 90000, CreatedAt = new DateTime(2026, 12, 1, 9, 45, 0) },
            new Booking { Id = 9, GuestId = 4, RoomId = 6, CheckIn = new DateOnly(2027, 1, 10), CheckOut = new DateOnly(2027, 1, 13), NumberOfGuests = 3, Status = BookingStatus.Pending, TotalPrice = 84000, CreatedAt = new DateTime(2026, 12, 10, 19, 0, 0) },
            new Booking { Id = 10, GuestId = 5, RoomId = 1, CheckIn = new DateOnly(2027, 2, 5), CheckOut = new DateOnly(2027, 2, 7), NumberOfGuests = 1, Status = BookingStatus.Confirmed, TotalPrice = 24000, CreatedAt = new DateTime(2026, 12, 5, 11, 30, 0) }
        );
        modelBuilder.Entity<Review>().HasData(
             new Review { Id = 1, BookingId = 1, Rating = 5, Comment = "Nagyon tiszta szoba, kedves személyzet.", CreatedAt = new DateTime(2026, 6, 14, 10, 0, 0) },
            new Review { Id = 2, BookingId = 2, Rating = 4, Comment = "Kényelmes ágy, csendes környék.", CreatedAt = new DateTime(2026, 7, 6, 9, 30, 0) },
              new Review { Id = 3, BookingId = 3, Rating = 5, Comment = "Tökéletes családi nyaraláshoz.", CreatedAt = new DateTime(2026, 7, 21, 20, 0, 0) },
            new Review { Id = 4, BookingId = 5, Rating = 3, Comment = "Szép apartman, de a wifi lassú volt.", CreatedAt = new DateTime(2026, 9, 15, 8, 0, 0) }
        );
    }
}