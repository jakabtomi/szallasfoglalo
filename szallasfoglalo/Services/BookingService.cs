using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Services;

public class BookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Validálja a foglalás létrehozásához szükséges üzleti szabályokat.
    /// </summary>
    public async Task<(bool Valid, string? Error)> ValidateCreateBookingAsync(int guestId, int roomId, DateOnly checkIn, DateOnly checkOut, int numberOfGuests)
    {
        // 1. Szoba létezik-e?
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .FirstOrDefaultAsync(r => r.Id == roomId);
        if (room == null)
            return (false, "A szoba nem létezik");

        // 2. Szoba aktív-e?
        if (!room.IsActive)
            return (false, "Ez a szoba nem foglalható (inaktív)");

        // 3. Vendég létezik-e?
        var guest = await _context.Guests.FirstOrDefaultAsync(g => g.Id == guestId);
        if (guest == null)
            return (false, "A vendég nem létezik");

        // 4. Vendégek száma nem lehet több a szoba kapacitásánál
        if (numberOfGuests > room.RoomType.Capacity)
            return (false, $"Túl sok vendég a szoba kapacitásához (max: {room.RoomType.Capacity})");

        // 5. Felhasználók száma >= 1
        if (numberOfGuests < 1)
            return (false, "Legalább 1 vendégnek kell lennie");

        // 6. CheckOut > CheckIn
        if (checkOut <= checkIn)
            return (false, "A kijelentkezés dátuma később kell, hogy legyen, mint a bejelentkezésé");

        // 7. Nincsen már egy nem lemondott foglalás ugyanerre az időszakra erre a szobára
        var conflictingBooking = await _context.Bookings
            .Where(b => b.RoomId == roomId &&
                        b.Status != BookingStatus.Cancelled &&
                        b.CheckIn < checkOut &&
                        b.CheckOut > checkIn)
            .FirstOrDefaultAsync();

        if (conflictingBooking != null)
            return (false, "Ez a szoba már foglalt az adott időszakban");

        return (true, null);
    }

    /// <summary>
    /// Validálja az állapotváltást.
    /// </summary>
    public (bool Valid, string? Error) ValidateStatusTransition(BookingStatus currentStatus, BookingStatus newStatus)
    {
        // Érvényes állapotváltások: Pending -> Confirmed -> CheckedIn -> CheckedOut
        //                           vagy: (bármelyikből) -> Cancelled

        if (currentStatus == newStatus)
            return (true, null);

        if (newStatus == BookingStatus.Cancelled)
            return (true, null); // Minden állapotból lehet lemondani (majd részletezünk)

        var transitions = new Dictionary<BookingStatus, List<BookingStatus>>
        {
            { BookingStatus.Pending, new List<BookingStatus> { BookingStatus.Confirmed, BookingStatus.Cancelled } },
            { BookingStatus.Confirmed, new List<BookingStatus> { BookingStatus.CheckedIn, BookingStatus.Cancelled } },
            { BookingStatus.CheckedIn, new List<BookingStatus> { BookingStatus.CheckedOut, BookingStatus.Cancelled } },
            { BookingStatus.CheckedOut, new List<BookingStatus> { BookingStatus.Cancelled } },
            { BookingStatus.Cancelled, new List<BookingStatus>() }
        };

        if (!transitions.ContainsKey(currentStatus) || !transitions[currentStatus].Contains(newStatus))
            return (false, $"Érvénytelen állapotváltás: {currentStatus} -> {newStatus}");

        return (true, null);
    }

    /// <summary>
    /// Validálja a lemondást - csak az érkezés napja előtt lehet lemondani.
    /// </summary>
    public (bool Valid, string? Error) ValidateCancellation(DateOnly checkInDate)
    {
        if (DateOnly.FromDateTime(DateTime.UtcNow.Date) >= checkInDate)
            return (false, "Nem lehet lemondani az érkezés napja után");

        return (true, null);
    }

    /// <summary>
    /// Kalkulálja a teljes árat: éjszakák száma × szobatípus éjszakánkénti ára.
    /// </summary>
    public int CalculateTotalPrice(DateOnly checkIn, DateOnly checkOut, int pricePerNight)
    {
        var nights = (checkOut.ToDateTime(TimeOnly.MinValue) - checkIn.ToDateTime(TimeOnly.MinValue)).Days;
        return nights * pricePerNight;
    }

    /// <summary>
    /// Lekérdezi az elérhető szobákat egy adott időszakra és kapacitásra.
    /// </summary>
    public async Task<List<Room>> GetAvailableRoomsAsync(DateOnly checkIn, DateOnly checkOut, int requiredCapacity)
    {
        return await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Bookings)
            .Where(r => r.IsActive &&
                        r.RoomType.Capacity >= requiredCapacity &&
                        !r.Bookings.Where(b => b.Status != BookingStatus.Cancelled)
                            .Any(b => b.CheckIn < checkOut && b.CheckOut > checkIn))
            .ToListAsync();
    }
}
