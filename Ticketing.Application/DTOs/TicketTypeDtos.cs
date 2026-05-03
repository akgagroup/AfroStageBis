namespace Ticketing.Application.DTOs;

public sealed record TicketTypeRequest(string Name, string? Description, decimal Price, string Currency, int Capacity, bool IsActive);
public sealed record TicketTypeResponse(Guid Id, Guid EventId, string Name, string? Description, decimal Price, string Currency, int Capacity, int SoldQuantity, bool IsActive);
