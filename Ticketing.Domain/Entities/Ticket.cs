using Ticketing.Domain.Enums;

namespace Ticketing.Domain.Entities;

public sealed class Ticket
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid EventId { get; set; }
    public Guid TicketTypeId { get; set; }
    public Guid OrderItemId { get; set; }
    public Guid OwnerUserId { get; set; }
    public string HolderName { get; set; } = string.Empty;
    public string HolderEmail { get; set; } = string.Empty;
    public string UniqueCode { get; set; } = string.Empty;
    public string SecureTokenHash { get; set; } = string.Empty;
    public TicketStatus Status { get; set; } = TicketStatus.Valid;
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public Event? Event { get; set; }
    public TicketType? TicketType { get; set; }
    public OrderItem? OrderItem { get; set; }
    public User? OwnerUser { get; set; }
    public ICollection<TicketTransfer> Transfers { get; set; } = new List<TicketTransfer>();
    public ICollection<CheckIn> CheckIns { get; set; } = new List<CheckIn>();
}
