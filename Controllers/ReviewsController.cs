using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Szallasfoglalo.Data;
using Szallasfoglalo.Dtos;
using Szallasfoglalo.Models;

namespace Szallasfoglalo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReviewsController : ControllerBase
{
    private readonly AppDbContext _context;

    public ReviewsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ReviewDto>>> GetAll(
        int? roomId, int? minRating,
        string sortBy = "createdAt", bool desc = true, int page = 1, int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return Problem(detail: "A page legalább 1, a pageSize pedig 1 és 100 között lehet.", statusCode: 400);
        }

        var query = _context.Reviews.AsQueryable();
        if (roomId.HasValue)
        {
            query = query.Where(r => r.Booking.RoomId == roomId.Value);
        }
        if (minRating.HasValue)
        {
            query = query.Where(r => r.Rating >= minRating.Value);
        }

        query = (sortBy.ToLower(), desc) switch
        {
            ("rating", false) => query.OrderBy(r => r.Rating),
            ("rating", true) => query.OrderByDescending(r => r.Rating),
            (_, true) => query.OrderByDescending(r => r.CreatedAt),
            _ => query.OrderBy(r => r.CreatedAt)
        };

        int totalCount = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new ReviewDto
            {
                Id = r.Id,
                BookingId = r.BookingId,
                RoomNumber = r.Booking.Room.Number,
                GuestName = r.Booking.Guest.Name,
                Rating = r.Rating,
                Comment = r.Comment,
                CreatedAt = r.CreatedAt
            })
            .ToListAsync();

        return new PagedResult<ReviewDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }
    [HttpGet("{id}")]
    public async Task<ActionResult<ReviewDto>> GetById(int id)
    {
        var review = await _context.Reviews
            .Include(r => r.Booking).ThenInclude(b => b.Room)
            .Include(r => r.Booking).ThenInclude(b => b.Guest)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (review == null)
        {
            return NotFound();
        }

        return ToDto(review);
    }
    [HttpPost]
    public async Task<ActionResult<ReviewDto>> Create(ReviewInputDto input)
    {
        var booking = await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Guest)
            .FirstOrDefaultAsync(b => b.Id == input.BookingId);

        if (booking == null)
        {
            return Problem(detail: "A megadott foglalás nem létezik.", statusCode: 400);
        }

        if (booking.Status != BookingStatus.CheckedOut)
        {
            return Problem(detail: "Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni.", statusCode: 422);
        }
        bool alreadyReviewed = await _context.Reviews.AnyAsync(r => r.BookingId == input.BookingId);
        if (alreadyReviewed)
        {
            return Problem(detail: "Ehhez a foglaláshoz már tartozik értékelés.", statusCode: 409);
        }

        var review = new Review
        {
            Booking = booking,
            Rating = input.Rating,
            Comment = input.Comment,
            CreatedAt = DateTime.Now
        };

        _context.Reviews.Add(review);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = review.Id }, ToDto(review));
    }

    private static ReviewDto ToDto(Review review)
    {
        return new ReviewDto
        {
            Id = review.Id,
            BookingId = review.BookingId,
            RoomNumber = review.Booking.Room.Number,
            GuestName = review.Booking.Guest.Name,
            Rating = review.Rating,
            Comment = review.Comment,
            CreatedAt = review.CreatedAt
        };
    }
}