
namespace Szallasfoglalo.Models;

public class Booking
{
    public int Id { get; set; }

    public int GuestId { get; set; }
    public Guest Guest { get; set; } = null!;

    public int RoomId { get; set; }
    public Room Room { get; set; } = null!;

    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public BookingStatus Status { get; set; }
    public int TotalPrice { get; set; }      // forintban
    public DateTime CreatedAt { get; set; }

    public Review? Review { get; set; }
}