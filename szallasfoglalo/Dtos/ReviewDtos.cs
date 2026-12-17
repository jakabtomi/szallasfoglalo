using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalo.Dtos;

public class ReviewDto
{
    public int Id { get; set; }
     public int BookingId { get; set; }
    public string RoomNumber { get; set; } = string.Empty;
   public string GuestName { get; set; } = string.Empty;
    public int Rating { get; set; }
     public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReviewInputDto
{
    [Range(1, int.MaxValue, ErrorMessage = "A foglalás azonosítójának megadása kötelező.")]
    public int BookingId { get; set; }

    [Range(1, 5, ErrorMessage = "Az értékelés 1 és 5 között lehet.")]
    public int Rating { get; set; }

    [MaxLength(1000, ErrorMessage = "A vélemény legfeljebb 1000 karakter lehet.")]
    public string? Comment { get; set; }
}