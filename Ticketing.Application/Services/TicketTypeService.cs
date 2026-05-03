using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Services;

public sealed class TicketTypeService(ITicketingDbContext db)
{
    public async Task<IReadOnlyCollection<TicketTypeResponse>> GetForEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await db.TicketTypes
            .Where(x => x.EventId == eventId)
            .OrderBy(x => x.Price)
            .Select(x => ToResponse(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<TicketTypeResponse>> CreateAsync(Guid userId, Guid eventId, TicketTypeRequest request, CancellationToken cancellationToken = default)
    {
        if (!await OwnsEventAsync(userId, eventId, cancellationToken))
        {
            return Result<TicketTypeResponse>.Fail("Event not found.");
        }

        var validation = Validate(request);
        if (validation is not null)
        {
            return Result<TicketTypeResponse>.Fail(validation);
        }

        var item = new TicketType
        {
            EventId = eventId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            Currency = request.Currency.Trim().ToUpperInvariant(),
            Capacity = request.Capacity,
            IsActive = request.IsActive
        };

        db.TicketTypes.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return Result<TicketTypeResponse>.Ok(ToResponse(item));
    }

    public async Task<Result<TicketTypeResponse>> UpdateAsync(Guid userId, Guid ticketTypeId, TicketTypeRequest request, CancellationToken cancellationToken = default)
    {
        var item = await db.TicketTypes.Include(x => x.Event).ThenInclude(x => x!.Organizer).SingleOrDefaultAsync(x => x.Id == ticketTypeId, cancellationToken);
        if (item?.Event?.Organizer?.OwnerUserId != userId)
        {
            return Result<TicketTypeResponse>.Fail("Ticket type not found.");
        }

        var validation = Validate(request);
        if (validation is not null)
        {
            return Result<TicketTypeResponse>.Fail(validation);
        }

        item.Name = request.Name.Trim();
        item.Description = request.Description?.Trim();
        item.Price = request.Price;
        item.Currency = request.Currency.Trim().ToUpperInvariant();
        item.Capacity = request.Capacity;
        item.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return Result<TicketTypeResponse>.Ok(ToResponse(item));
    }

    private async Task<bool> OwnsEventAsync(Guid userId, Guid eventId, CancellationToken cancellationToken)
    {
        return await db.Events.Include(x => x.Organizer).AnyAsync(x => x.Id == eventId && x.Organizer!.OwnerUserId == userId, cancellationToken);
    }

    private static string? Validate(TicketTypeRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || request.Price < 0 || request.Capacity <= 0 || string.IsNullOrWhiteSpace(request.Currency))
        {
            return "Ticket type name, positive capacity, currency and non-negative price are required.";
        }

        return null;
    }

    private static TicketTypeResponse ToResponse(TicketType item) =>
        new(item.Id, item.EventId, item.Name, item.Description, item.Price, item.Currency, item.Capacity, item.SoldQuantity, item.IsActive);
}
