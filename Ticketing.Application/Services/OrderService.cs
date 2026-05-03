using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Services;

public sealed class OrderService(ITicketingDbContext db, ITicketQrService qrService)
{
    public async Task<Result<OrderPreviewResponse>> PreviewAsync(OrderPreviewRequest request, CancellationToken cancellationToken = default)
    {
        var lines = new List<OrderPreviewLineResponse>();
        foreach (var item in request.Items)
        {
            var ticketType = await db.TicketTypes.SingleOrDefaultAsync(x => x.Id == item.TicketTypeId && x.IsActive, cancellationToken);
            if (ticketType is null || item.Quantity <= 0)
            {
                return Result<OrderPreviewResponse>.Fail("Invalid ticket type or quantity.");
            }

            if (ticketType.SoldQuantity + item.Quantity > ticketType.Capacity)
            {
                return Result<OrderPreviewResponse>.Fail($"Not enough capacity for {ticketType.Name}.");
            }

            lines.Add(new OrderPreviewLineResponse(ticketType.Id, ticketType.Name, item.Quantity, ticketType.Price, ticketType.Price * item.Quantity));
        }

        var currency = lines.FirstOrDefault()?.TicketTypeId is null ? "EUR" : await ResolveCurrencyAsync(request.Items.First().TicketTypeId, cancellationToken);
        return Result<OrderPreviewResponse>.Ok(new OrderPreviewResponse(lines.Sum(x => x.TotalPrice), currency, lines));
    }

    public async Task<Result<OrderResponse>> CreateAsync(Guid buyerUserId, CreateOrderRequest request, CancellationToken cancellationToken = default)
    {
        var preview = await PreviewAsync(new OrderPreviewRequest(request.Items), cancellationToken);
        if (!preview.Succeeded || preview.Value is null)
        {
            return Result<OrderResponse>.Fail(preview.Error ?? "Order preview failed.");
        }

        var order = new Order
        {
            BuyerUserId = buyerUserId,
            TotalAmount = preview.Value.TotalAmount,
            Currency = preview.Value.Currency,
            StripeCheckoutSessionId = $"checkout_pending_{Guid.NewGuid():N}"
        };

        foreach (var requestedItem in request.Items)
        {
            var ticketType = await db.TicketTypes.Include(x => x.Event).SingleAsync(x => x.Id == requestedItem.TicketTypeId, cancellationToken);
            ticketType.SoldQuantity += requestedItem.Quantity;
            var orderItem = new OrderItem
            {
                Order = order,
                TicketTypeId = ticketType.Id,
                Quantity = requestedItem.Quantity,
                UnitPrice = ticketType.Price,
                TotalPrice = ticketType.Price * requestedItem.Quantity
            };

            for (var i = 0; i < requestedItem.Quantity; i++)
            {
                var token = qrService.GenerateSecureToken();
                orderItem.Tickets.Add(new Ticket
                {
                    EventId = ticketType.EventId,
                    TicketTypeId = ticketType.Id,
                    OwnerUserId = buyerUserId,
                    HolderName = "Buyer",
                    HolderEmail = string.Empty,
                    UniqueCode = $"TKT-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..24],
                    SecureTokenHash = qrService.HashToken(token)
                });
            }

            order.Items.Add(orderItem);
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        return Result<OrderResponse>.Ok(new OrderResponse(order.Id, order.TotalAmount, order.Currency, order.Status.ToString(), null));
    }

    private async Task<string> ResolveCurrencyAsync(Guid ticketTypeId, CancellationToken cancellationToken)
    {
        return await db.TicketTypes.Where(x => x.Id == ticketTypeId).Select(x => x.Currency).SingleAsync(cancellationToken);
    }
}
