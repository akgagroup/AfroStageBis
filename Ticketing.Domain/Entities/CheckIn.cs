namespace Ticketing.Domain.Entities;

public sealed class CheckIn
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }
    public Guid EventId { get; set; }
    public Guid? ScannedByUserId { get; set; }
    public DateTimeOffset CheckedInAt { get; set; } = DateTimeOffset.UtcNow;
    public string? DeviceId { get; set; }

    public Ticket? Ticket { get; set; }
    public Event? Event { get; set; }
    public User? ScannedByUser { get; set; }
}
