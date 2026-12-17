using System.ComponentModel.DataAnnotations;

namespace Szallasfoglalo.Dtos;

public class GuestDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime RegisteredAt { get; set; }
}

public class GuestInputDto
{
    [Required(ErrorMessage = "A név megadása kötelező.")]
    [MaxLength(100, ErrorMessage = "A név legfeljebb 100 karakter lehet.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Az e-mail cím megadása kötelező.")]
    [EmailAddress(ErrorMessage = "Az e-mail cím formátuma hibás.")]
    [MaxLength(200, ErrorMessage = "Az e-mail cím legfeljebb 200 karakter lehet.")]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30, ErrorMessage = "A telefonszám legfeljebb 30 karakter lehet.")]
    public string? Phone { get; set; }
}