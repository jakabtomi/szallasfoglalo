using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.DTOs;
using Szallasfoglalo.Models;
using Szallasfoglalo.Services;

namespace Szallasfoglalo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public BookingsController(AppDbContext context, BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    /// <summary>
    /// Foglaláslista - szűrhető, rendezhető, lapozható
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<BookingListResponse>> GetBookings(
        [FromQuery] DateTime? checkInFrom,
        [FromQuery] DateTime? checkInTo,
        [FromQuery] BookingStatus? status,
        [FromQuery] int? guestId,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        // Validáció
        if (pageNumber < 1 || pageSize < 1)
            return BadRequest(new ProblemDetails 
            { 
                Detail = "Az oldal száma és az oldal mérete legalább 1 kell, hogy legyen",
                Status = 400
            });

        // Lekérdezés felépítése
        var query = _context.Bookings.AsQueryable();

        if (checkInFrom.HasValue)
            query = query.Where(b => b.CheckIn >= DateOnly.FromDateTime(checkInFrom.Value));

        if (checkInTo.HasValue)
            query = query.Where(b => b.CheckIn <= DateOnly.FromDateTime(checkInTo.Value));

        if (status.HasValue)
            query = query.Where(b => b.Status == status.Value);

        if (guestId.HasValue)
            query = query.Where(b => b.GuestId == guestId.Value);

        // Összes találat száma
        var totalCount = await query.CountAsync();

        // Lapozás és szűrés az adatbázisban
        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Include(b => b.Room)
            .Include(b => b.Guest)
            .Include(b => b.Review)
            .ToListAsync();

        var response = new BookingListResponse
        {
            Bookings = bookings.Select(b => new BookingDTO
            {
                Id = b.Id,
                GuestId = b.GuestId,
                RoomId = b.RoomId,
                CheckIn = b.CheckIn,
                CheckOut = b.CheckOut,
                NumberOfGuests = b.NumberOfGuests,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                CreatedAt = b.CreatedAt,
                HasReview = b.Review != null
            }).ToList(),
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };

        return Ok(response);
    }

    /// <summary>
    /// Egy foglalás lekérdezése
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BookingDTO>> GetBooking(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Guest)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound(new ProblemDetails
            {
                Detail = "A foglalás nem található",
                Status = 404
            });

        return Ok(new BookingDTO
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            HasReview = booking.Review != null
        });
    }

    /// <summary>
    /// Új foglalás létrehozása
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookingDTO>> CreateBooking(CreateBookingRequest request)
    {
        // Üzleti szabályok ellenőrzése
        var (valid, error) = await _bookingService.ValidateCreateBookingAsync(
            request.GuestId,
            request.RoomId,
            request.CheckIn,
            request.CheckOut,
            request.NumberOfGuests);

        if (!valid)
        {
            return BadRequest(new ProblemDetails
            {
                Detail = error,
                Status = 400
            });
        }

        // Szobatípus lekérdezése az ár kiszámításához
        var room = await _context.Rooms
            .Include(r => r.RoomType)
            .FirstAsync(r => r.Id == request.RoomId);

        // Ár kalkuláció
        var totalPrice = _bookingService.CalculateTotalPrice(
            request.CheckIn,
            request.CheckOut,
            room.RoomType.PricePerNight);

        var booking = new Booking
        {
            GuestId = request.GuestId,
            RoomId = request.RoomId,
            CheckIn = request.CheckIn,
            CheckOut = request.CheckOut,
            NumberOfGuests = request.NumberOfGuests,
            Status = BookingStatus.Pending,
            TotalPrice = totalPrice,
            CreatedAt = DateTime.UtcNow
        };

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetBooking), new { id = booking.Id }, new BookingDTO
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            HasReview = false
        });
    }

    /// <summary>
    /// Foglalás módosítása (állapotváltás)
    /// </summary>
    [HttpPatch("{id}")]
    public async Task<ActionResult<BookingDTO>> UpdateBooking(int id, UpdateBookingRequest request)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Guest)
            .Include(b => b.Review)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound(new ProblemDetails
            {
                Detail = "A foglalás nem található",
                Status = 404
            });

        if (!request.Status.HasValue)
            return BadRequest(new ProblemDetails
            {
                Detail = "Az 'Status' mező szükséges",
                Status = 400
            });

        var newStatus = request.Status.Value;

        // Állapotváltás validáció
        var (valid, error) = _bookingService.ValidateStatusTransition(booking.Status, newStatus);
        if (!valid)
            return BadRequest(new ProblemDetails
            {
                Detail = error,
                Status = 400
            });

        // Lemondás validáció
        if (newStatus == BookingStatus.Cancelled)
        {
            var (validCancel, cancelError) = _bookingService.ValidateCancellation(booking.CheckIn);
            if (!validCancel)
                return BadRequest(new ProblemDetails
                {
                    Detail = cancelError,
                    Status = 422
                });
        }

        booking.Status = newStatus;
        await _context.SaveChangesAsync();

        return Ok(new BookingDTO
        {
            Id = booking.Id,
            GuestId = booking.GuestId,
            RoomId = booking.RoomId,
            CheckIn = booking.CheckIn,
            CheckOut = booking.CheckOut,
            NumberOfGuests = booking.NumberOfGuests,
            Status = booking.Status,
            TotalPrice = booking.TotalPrice,
            CreatedAt = booking.CreatedAt,
            HasReview = booking.Review != null
        });
    }

    /// <summary>
    /// Foglalás törlése (csak Pending és Cancelled állapotban)
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);

        if (booking == null)
            return NotFound(new ProblemDetails
            {
                Detail = "A foglalás nem található",
                Status = 404
            });

        if (booking.Status != BookingStatus.Pending && booking.Status != BookingStatus.Cancelled)
            return BadRequest(new ProblemDetails
            {
                Detail = "Csak függőben lévő vagy lemondott foglalásokat lehet törölni",
                Status = 400
            });

        _context.Bookings.Remove(booking);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
