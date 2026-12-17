using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.Dtos;
using Szallasfoglalo.Models;
using Szallasfoglalo.Services;

namespace Szallasfoglalo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public RoomsController(AppDbContext context, BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<RoomDto>>> GetAll(
        int? roomTypeId, int? floor, bool? isActive,
        string sortBy = "number", bool desc = false, int page = 1, int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return Problem(detail: "A page legalább 1, a pageSize pedig 1 és 100 között lehet.", statusCode: 400);
        }

        var query = _context.Rooms.AsQueryable();

        if (roomTypeId.HasValue)
        {
            query = query.Where(r => r.RoomTypeId == roomTypeId.Value);
        }
        if (floor.HasValue)
        {
            query = query.Where(r => r.Floor == floor.Value);
        }
        if (isActive.HasValue)
        {
            query = query.Where(r => r.IsActive == isActive.Value);
        }

        query = (sortBy.ToLower(), desc) switch
        {
            ("floor", false) => query.OrderBy(r => r.Floor).ThenBy(r => r.Number),
            ("floor", true) => query.OrderByDescending(r => r.Floor).ThenBy(r => r.Number),
            (_, true) => query.OrderByDescending(r => r.Number),
            _ => query.OrderBy(r => r.Number)
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new RoomDto
            {
                Id = r.Id,
                Number = r.Number,
                Floor = r.Floor,
                IsActive = r.IsActive,
                RoomTypeId = r.RoomTypeId,
                RoomTypeName = r.RoomType.Name
            })
            .ToListAsync();

        return new PagedResult<RoomDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<RoomDto>>> GetAvailable(
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut,
        [FromQuery] int requiredCapacity)
    {
        if (checkOut <= checkIn)
        {
            return Problem(detail: "A kijelentkezés dátumának későbbinek kell lennie a bejelentkezés dátumánál.", statusCode: 400);
        }

        if (requiredCapacity < 1)
        {
            return Problem(detail: "A szükséges kapacitásnak legalább 1-nek kell lennie.", statusCode: 400);
        }

        var rooms = await _bookingService.GetAvailableRoomsAsync(checkIn, checkOut, requiredCapacity);
        return rooms.Select(ToDto).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetById(int id)
    {
        var room = await _context.Rooms.Include(r => r.RoomType).FirstOrDefaultAsync(r => r.Id == id);
        if (room == null)
        {
            return NotFound();
        }

        return ToDto(room);
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create(RoomInputDto input)
    {
        var roomType = await _context.RoomTypes.FindAsync(input.RoomTypeId);
        if (roomType == null)
        {
            return Problem(detail: "A megadott szobatípus nem létezik.", statusCode: 400);
        }

        string number = input.Number.Trim();

        bool numberTaken = await _context.Rooms.AnyAsync(r => r.Number == number);
        if (numberTaken)
        {
            return Problem(detail: "Már létezik szoba ezzel a szobaszámmal.", statusCode: 409);
        }

        var room = new Room
        {
            Number = number,
            Floor = input.Floor,
            RoomType = roomType,
            IsActive = input.IsActive
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, ToDto(room));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RoomInputDto input)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        bool roomTypeExists = await _context.RoomTypes.AnyAsync(t => t.Id == input.RoomTypeId);
        if (!roomTypeExists)
        {
            return Problem(detail: "A megadott szobatípus nem létezik.", statusCode: 400);
        }

        string number = input.Number.Trim();

        bool numberTaken = await _context.Rooms.AnyAsync(r => r.Number == number && r.Id != id);
        if (numberTaken)
        {
            return Problem(detail: "Már létezik szoba ezzel a szobaszámmal.", statusCode: 409);
        }

        room.Number = number;
        room.Floor = input.Floor;
        room.RoomTypeId = input.RoomTypeId;
        room.IsActive = input.IsActive;

        await _context.SaveChangesAsync();

        return NoContent();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        bool hasBookings = await _context.Bookings.AnyAsync(b => b.RoomId == id);
        if (hasBookings)
        {
            return Problem(
                detail: "A szoba nem törölhető, mert tartoznak hozzá foglalások. Inaktiválja a szobát (IsActive = false).",
                statusCode: 409);
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static RoomDto ToDto(Room room)
    {
        return new RoomDto
        {
            Id = room.Id,
            Number = room.Number,
            Floor = room.Floor,
            IsActive = room.IsActive,
            RoomTypeId = room.RoomTypeId,
            RoomTypeName = room.RoomType.Name
        };
    }
}