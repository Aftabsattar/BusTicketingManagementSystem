namespace BusTicketingManagementSystem.Models;

public class Schedule
{
    public Guid Id { get; set; }
    public Guid BusId { get; set; }
    public Bus Bus { get; set; } = null!;
    public Guid  RouteId { get; set; }
    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }
}
