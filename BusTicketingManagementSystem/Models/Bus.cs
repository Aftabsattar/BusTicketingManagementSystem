namespace BusTicketingManagementSystem.Models;

public class Bus
{
    public Guid Id { get; set; }
    public string BusNumber { get; set; } = null!;
    public string DriverName { get; set; } = null!;
    public int Capacity { get; set; }
    public string Route { get; set; } = null!;
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
    public decimal TicketPrice { get; set; }
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
