namespace Szallasfoglalo.Models;

public class RoomType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public int PricePerNight { get; set; }   // forintban, egész szám
    public string? Description { get; set; }

    public List<Room> Rooms { get; set; } = new();
}