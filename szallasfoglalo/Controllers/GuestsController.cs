using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.Dtos;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
     private readonly AppDbContext _context;

    public GuestsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<GuestDto>>> GetAll(
        string? search, string sortBy = "name", bool desc = false, int page = 1, int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return Problem(detail: "A page legalább 1, a pageSize pedig 1 és 100 között lehet.", statusCode: 400);
        }

        var query = _context.Guests.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(g => g.Name.Contains(search));
        }

        query = (sortBy.ToLower(), desc) switch
        {
            ("email", false) => query.OrderBy(g => g.Email),
            ("email", true) => query.OrderByDescending(g => g.Email),
            ("registeredat", false) => query.OrderBy(g => g.RegisteredAt),
            ("registeredat", true) => query.OrderByDescending(g => g.RegisteredAt),
            (_, true) => query.OrderByDescending(g => g.Name),
            _ => query.OrderBy(g => g.Name)
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
              .Take(pageSize)
            .Select(g => new GuestDto
            {
                Id = g.Id,
                  Name = g.Name,
                Email = g.Email,
             Phone = g.Phone,
                RegisteredAt = g.RegisteredAt
            })
            .ToListAsync();

        return new PagedResult<GuestDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<GuestDto>> GetById(int id)
    {
           var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        return ToDto(guest);
    }

    [HttpPost]
    public async Task<ActionResult<GuestDto>> Create(GuestInputDto input)
    {
        string email = input.Email.Trim().ToLower();

        bool emailTaken = await _context.Guests.AnyAsync(g => g.Email == email);
        if (emailTaken)
        {
            return Problem(detail: "Ezzel az e-mail címmel már regisztráltak vendéget.", statusCode: 409);
        }

        var guest = new Guest
        {
            Name = input.Name.Trim(),
            Email = email,
             Phone = input.Phone,
            RegisteredAt = DateTime.Now
        };

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = guest.Id }, ToDto(guest));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, GuestInputDto input)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        string email = input.Email.Trim().ToLower();

        bool emailTaken = await _context.Guests.AnyAsync(g => g.Email == email && g.Id != id);
        if (emailTaken)
        {
            return Problem(detail: "Ezzel az e-mail címmel már regisztráltak vendéget.", statusCode: 409);
        }

        guest.Name = input.Name.Trim();
        guest.Email = email;
         guest.Phone = input.Phone;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var guest = await _context.Guests.FindAsync(id);
        if (guest == null)
        {
            return NotFound();
        }

        bool hasBookings = await _context.Bookings.AnyAsync(b => b.GuestId == id);
        if (hasBookings)
        {
            return Problem(detail: "A vendég nem törölhető, mert tartoznak hozzá foglalások.", statusCode: 409);
        }

        _context.Guests.Remove(guest);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private static GuestDto ToDto(Guest guest)
    {
        return new GuestDto
        {
            Id = guest.Id,
            Name = guest.Name,
             Email = guest.Email,
              Phone = guest.Phone,
            RegisteredAt = guest.RegisteredAt
        };
    }
}