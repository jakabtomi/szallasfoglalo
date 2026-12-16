namespace Szallasfoglalo.DTOs;

using Szallasfoglalo.Models;

public class CreateBookingRequest
{
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
}

public class UpdateBookingRequest
{
    public BookingStatus? Status { get; set; }
}

public class BookingDTO
{
    public int Id { get; set; }
    public int GuestId { get; set; }
    public int RoomId { get; set; }
    public DateOnly CheckIn { get; set; }
    public DateOnly CheckOut { get; set; }
    public int NumberOfGuests { get; set; }
    public BookingStatus Status { get; set; }
    public int TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool HasReview { get; set; }
}

public class BookingListQueryParams
{
    public DateTime? CheckInFrom { get; set; }
    public DateTime? CheckInTo { get; set; }
    public BookingStatus? Status { get; set; }
    public int? GuestId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public class BookingListResponse
{
    public List<BookingDTO> Bookings { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
