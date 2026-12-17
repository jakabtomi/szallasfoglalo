using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalo.Dtos;

public class RoomDto
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public bool IsActive { get; set; }
    public int RoomTypeId { get; set; }
    public string RoomTypeName { get; set; } = string.Empty;
}

public class RoomInputDto
{
    [Required(ErrorMessage = "A szobaszám megadása kötelező.")]
    [MaxLength(10, ErrorMessage = "A szobaszám legfeljebb 10 karakter lehet.")]
    public string Number { get; set; } = string.Empty;

    [Range(0, 20, ErrorMessage = "Az emelet 0 és 20 között lehet.")]
    public int Floor { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "A szobatípus azonosítójának megadása kötelező.")]
    public int RoomTypeId { get; set; }

    public bool IsActive { get; set; } = true;
}