namespace Ticketing.Application.DTOs;

public sealed record OrderPreviewItemRequest(Guid TicketTypeId, int Quantity);
public sealed record OrderPreviewRequest(IReadOnlyCollection<OrderPreviewItemRequest> Items);
public sealed record OrderPreviewResponse(decimal TotalAmount, string Currency, IReadOnlyCollection<OrderPreviewLineResponse> Lines);
public sealed record OrderPreviewLineResponse(Guid TicketTypeId, string Name, int Quantity, decimal UnitPrice, decimal TotalPrice);
public sealed record CreateOrderRequest(IReadOnlyCollection<OrderPreviewItemRequest> Items);
public sealed record OrderResponse(Guid Id, decimal TotalAmount, string Currency, string Status, string? CheckoutUrl);
