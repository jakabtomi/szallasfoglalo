using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.Dtos;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomTypesController : ControllerBase
{
    private readonly AppDbContext _context;

    public RoomTypesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<RoomTypeDto>>> GetAll(
        int? minCapacity, string sortBy = "name", bool desc = false, int page = 1, int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return Problem(detail: "A page legalább 1, a pageSize pedig 1 és 100 között lehet.", statusCode: 400);
        }

        var query = _context.RoomTypes.AsQueryable();

        if (minCapacity.HasValue)
        {
            query = query.Where(t => t.Capacity >= minCapacity.Value);
        }

        query = (sortBy.ToLower(), desc) switch
        {
            ("price", false) => query.OrderBy(t => t.PricePerNight),
            ("price", true) => query.OrderByDescending(t => t.PricePerNight),
            ("capacity", false) => query.OrderBy(t => t.Capacity),
            ("capacity", true) => query.OrderByDescending(t => t.Capacity),
            (_, true) => query.OrderByDescending(t => t.Name),
            _ => query.OrderBy(t => t.Name)
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new RoomTypeDto
            {
                Id = t.Id,
                Name = t.Name,
                Capacity = t.Capacity,
                PricePerNight = t.PricePerNight,
                Description = t.Description
            })
            .ToListAsync();

        return new PagedResult<RoomTypeDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomTypeDto>> GetById(int id)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFound();
        }

        return ToDto(roomType);
    }

    [HttpPost]
    public async Task<ActionResult<RoomTypeDto>> Create(RoomTypeInputDto input)
    {
        string name = input.Name.Trim();

        bool nameTaken = await _context.RoomTypes.AnyAsync(t => t.Name == name);
        if (nameTaken)
        {
            return Problem(detail: "Már létezik ilyen nevű szobatípus.", statusCode: 409);
        }

        var roomType = new RoomType
        {
            Name = name,
            Capacity = input.Capacity,
            PricePerNight = input.PricePerNight,
            Description = input.Description
        };

        _context.RoomTypes.Add(roomType);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = roomType.Id }, ToDto(roomType));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, RoomTypeInputDto input)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFound();
        }

        string name = input.Name.Trim();

        bool nameTaken = await _context.RoomTypes.AnyAsync(t => t.Name == name && t.Id != id);
        if (nameTaken)
        {
            return Problem(detail: "Már létezik ilyen nevű szobatípus.", statusCode: 409);
        }

        roomType.Name = name;
        roomType.Capacity = input.Capacity;
        roomType.PricePerNight = input.PricePerNight;
        roomType.Description = input.Description;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var roomType = await _context.RoomTypes.FindAsync(id);
        if (roomType == null)
        {
            return NotFound();
        }

        bool hasRooms = await _context.Rooms.AnyAsync(r => r.RoomTypeId == id);
        if (hasRooms)
        {
            return Problem(detail: "A szobatípus nem törölhető, mert tartoznak hozzá szobák.", statusCode: 409);
        }

        _context.RoomTypes.Remove(roomType);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static RoomTypeDto ToDto(RoomType roomType)
    {
        return new RoomTypeDto
        {
            Id = roomType.Id,
            Name = roomType.Name,
            Capacity = roomType.Capacity,
            PricePerNight = roomType.PricePerNight,
            Description = roomType.Description
        };
    }
}