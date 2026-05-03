using Ticketing.Domain.Enums;

namespace Ticketing.Application.DTOs;

public sealed record TicketResponse(
    Guid Id,
    Guid EventId,
    string EventName,
    string TicketTypeName,
    string HolderName,
    string HolderEmail,
    string UniqueCode,
    TicketStatus Status);

public sealed record TransferTicketRequest(string ToEmail);
public sealed record TicketTransferResponse(Guid Id, Guid TicketId, string ToEmail, TicketTransferStatus Status, DateTimeOffset ExpiresAt);
public sealed record CheckInScanRequest(string Token, string? DeviceId);
public sealed record CheckInResponse(Guid TicketId, bool Accepted, string Message);
