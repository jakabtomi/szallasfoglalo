using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalo.Dtos;

public class RoomTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int PricePerNight { get; set; }
    public string? Description { get; set; }
}

public class RoomTypeInputDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [MaxLength(50, ErrorMessage = "A név legfeljebb 50 karakter lehet.")]
    public string Name { get; set; } = string.Empty;

    [Range(1, 10, ErrorMessage = "A férőhelyek száma 1 és 10 között lehet.")]
    public int Capacity { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Az éjszakánkénti árnak pozitívnak kell lennie.")]
    public int PricePerNight { get; set; }

    [MaxLength(500, ErrorMessage = "A leírás legfeljebb 500 karakter lehet.")]
    public string? Description { get; set; }
}