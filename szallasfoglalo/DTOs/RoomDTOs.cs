namespace Szallasfoglalo.DTOs;

public class RoomDTO
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public int Floor { get; set; }
    public bool IsActive { get; set; }
    public RoomTypeDTO RoomType { get; set; } = null!;
}

public class RoomTypeDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int PricePerNight { get; set; }
    public string? Description { get; set; }
}
