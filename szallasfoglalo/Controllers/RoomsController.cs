namespace Szallasfoglalo.Controllers;

using Microsoft.AspNetCore.Mvc;
using Szallasfoglalo.DTOs;
using Szallasfoglalo.Data;
using Szallasfoglalo.Services;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly BookingService _bookingService;

    public RoomsController(AppDbContext context, BookingService bookingService)
    {
        _context = context;
        _bookingService = bookingService;
    }

    [HttpGet("available")]
    public async Task<ActionResult<List<RoomDTO>>> GetAvailableRooms(
        [FromQuery] DateOnly checkIn,
        [FromQuery] DateOnly checkOut,
        [FromQuery] int requiredCapacity)
    {
        if (checkIn >= checkOut)
            return BadRequest(new { detail = "CheckIn must be before CheckOut", status = 400 });

        if (requiredCapacity <= 0)
            return BadRequest(new { detail = "RequiredCapacity must be greater than 0", status = 400 });

        var availableRooms = await _bookingService.GetAvailableRoomsAsync(checkIn, checkOut, requiredCapacity);

        var result = availableRooms.Select(r => new RoomDTO
        {
            Id = r.Id,
            Number = r.Number,
            Floor = r.Floor,
            IsActive = r.IsActive,
            RoomType = new RoomTypeDTO
            {
                Id = r.RoomType.Id,
                Name = r.RoomType.Name,
                Capacity = r.RoomType.Capacity,
                PricePerNight = r.RoomType.PricePerNight,
                Description = r.RoomType.Description
            }
        }).ToList();

        return Ok(result);
    }
}
