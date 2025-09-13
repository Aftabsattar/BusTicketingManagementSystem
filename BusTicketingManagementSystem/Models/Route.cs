namespace BusTicketingManagementSystem.Models;

public class Route
{
    public Guid Id { get; set; }
    public string StartLocation { get; set; } = null!;
    public string EndLocation { get; set; } = null!;
    public TimeSpan Duration { get; set; }
    public decimal Distance { get; set; }
    public ICollection<Bus> Buses { get; set; } = new List<Bus>();
}