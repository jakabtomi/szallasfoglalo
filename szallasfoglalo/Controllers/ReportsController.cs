namespace Szallasfoglalo.Controllers;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReportsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet("occupancy-by-roomtype")]
    public async Task<ActionResult<List<OccupancyByRoomTypeReport>>> GetOccupancyByRoomType(
        [FromQuery] DateOnly? checkInFrom,
        [FromQuery] DateOnly? checkInTo)
    {
        var query = _context.Bookings
            .Where(b => b.Status != Models.BookingStatus.Cancelled)
            .AsQueryable();

        if (checkInFrom.HasValue)
            query = query.Where(b => b.CheckIn >= checkInFrom.Value);

        if (checkInTo.HasValue)
            query = query.Where(b => b.CheckIn <= checkInTo.Value);

        var report = await query
            .Include(b => b.Room)
            .ThenInclude(r => r.RoomType)
            .GroupBy(b => new { b.Room.RoomType.Id, b.Room.RoomType.Name })
            .Select(g => new OccupancyByRoomTypeReport
            {
                RoomTypeId = g.Key.Id,
                RoomTypeName = g.Key.Name,
                BookingCount = g.Count(),
                TotalNights = g.Sum(b => (b.CheckOut.DayNumber - b.CheckIn.DayNumber))
            })
            .OrderBy(r => r.RoomTypeName)
            .ToListAsync();

        return Ok(report);
    }

    [HttpGet("revenue-by-period")]
    public async Task<ActionResult<List<RevenueByPeriodReport>>> GetRevenueByPeriod(
        [FromQuery] DateOnly? periodStart,
        [FromQuery] DateOnly? periodEnd)
    {
        var query = _context.Bookings
            .Where(b => b.Status == Models.BookingStatus.CheckedOut)
            .AsQueryable();

        if (periodStart.HasValue)
            query = query.Where(b => b.CheckOut >= periodStart.Value);

        if (periodEnd.HasValue)
            query = query.Where(b => b.CheckIn <= periodEnd.Value);

        var report = await query
            .GroupBy(b => b.CheckIn.Year * 10000 + b.CheckIn.Month * 100 + b.CheckIn.Day)
            .Select(g => new RevenueByPeriodReport
            {
                Date = g.First().CheckIn,
                Revenue = g.Sum(b => b.TotalPrice)
            })
            .OrderBy(r => r.Date)
            .ToListAsync();

        return Ok(report);
    }

    [HttpGet("average-rating-by-room")]
    public async Task<ActionResult<List<AverageRatingByRoomReport>>> GetAverageRatingByRoom()
    {
        var report = await _context.Rooms
            .Include(r => r.RoomType)
            .Include(r => r.Bookings)
            .ThenInclude(b => b.Review)
            .Select(r => new AverageRatingByRoomReport
            {
                RoomId = r.Id,
                RoomNumber = r.Number,
                RoomTypeName = r.RoomType.Name,
                AverageRating = r.Bookings
                    .Where(b => b.Review != null)
                    .Any()
                    ? Math.Round(r.Bookings
                        .Where(b => b.Review != null)
                        .Average(b => b.Review!.Rating), 2)
                    : 0,
                ReviewCount = r.Bookings.Count(b => b.Review != null)
            })
            .OrderBy(r => r.RoomNumber)
            .ToListAsync();

        return Ok(report);
    }

    [HttpGet("top-guests")]
    public async Task<ActionResult<List<TopGuestsReport>>> GetTopGuests(
        [FromQuery] int limit = 10)
    {
        if (limit <= 0 || limit > 100)
            limit = 10;

        var report = await _context.Bookings
            .Where(b => b.Status != Models.BookingStatus.Cancelled)
            .Include(b => b.Guest)
            .GroupBy(b => new { b.Guest.Id, b.Guest.Name, b.Guest.Email })
            .Select(g => new TopGuestsReport
            {
                GuestId = g.Key.Id,
                GuestName = g.Key.Name,
                GuestEmail = g.Key.Email,
                BookingCount = g.Count(),
                TotalSpent = g.Sum(b => b.TotalPrice)
            })
            .OrderByDescending(r => r.BookingCount)
            .ThenByDescending(r => r.TotalSpent)
            .Take(limit)
            .ToListAsync();

        return Ok(report);
    }
}

public class OccupancyByRoomTypeReport
{
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
    public int BookingCount { get; set; }
    public int TotalNights { get; set; }
}

public class RevenueByPeriodReport
{
    public DateOnly Date { get; set; }
    public int Revenue { get; set; }
}

public class AverageRatingByRoomReport
{
    public int RoomId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public class TopGuestsReport
{
    public int GuestId { get; set; }
    public string GuestName { get; set; } = string.Empty;
    public string GuestEmail { get; set; } = string.Empty;
    public int BookingCount { get; set; }
    public int TotalSpent { get; set; }
}
