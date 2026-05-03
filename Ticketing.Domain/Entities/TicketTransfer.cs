using Ticketing.Domain.Enums;

namespace Ticketing.Domain.Entities;

public sealed class TicketTransfer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TicketId { get; set; }
    public Guid FromUserId { get; set; }
    public Guid? ToUserId { get; set; }
    public string ToEmail { get; set; } = string.Empty;
    public TicketTransferStatus Status { get; set; } = TicketTransferStatus.Pending;
    public DateTimeOffset ExpiresAt { get; set; } = DateTimeOffset.UtcNow.AddDays(7);
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AcceptedAt { get; set; }

    public Ticket? Ticket { get; set; }
    public User? FromUser { get; set; }
    public User? ToUser { get; set; }
}
