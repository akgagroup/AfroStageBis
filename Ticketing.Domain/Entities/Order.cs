using Ticketing.Domain.Enums;

namespace Ticketing.Domain.Entities;

public sealed class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BuyerUserId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public decimal TotalAmount { get; set; }
    public string Currency { get; set; } = "EUR";
    public string? StripeCheckoutSessionId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? PaidAt { get; set; }

    public User? BuyerUser { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}
