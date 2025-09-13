namespace BusTicketingManagementSystem.Models;

public class Ticket
{
    public string PassengerName { get; set; } = null!;
    public string PassengerPhone { get; set; } = null!;
    public int PassengerCNIC { get; set; }
    public Guid BusId { get; set; }
    public Bus Bus { get; set; } = null!;
    public DateTime BookingDate { get; set; }
    public decimal Price { get; set; }
}