using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;
using Ticketing.Domain.Enums;

namespace Ticketing.Application.Services;

public sealed class EventService(ITicketingDbContext db)
{
    public async Task<IReadOnlyCollection<EventResponse>> GetOrganizerEventsAsync(Guid userId, Guid organizerId, CancellationToken cancellationToken = default)
    {
        if (!await OwnsOrganizerAsync(userId, organizerId, cancellationToken))
        {
            return [];
        }

        return await db.Events
            .Where(x => x.OrganizerId == organizerId)
            .OrderByDescending(x => x.StartsAt)
            .Select(x => ToResponse(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<EventResponse>> CreateAsync(Guid userId, Guid organizerId, EventRequest request, CancellationToken cancellationToken = default)
    {
        if (!await OwnsOrganizerAsync(userId, organizerId, cancellationToken))
        {
            return Result<EventResponse>.Fail("Organizer not found.");
        }

        var validation = Validate(request);
        if (validation is not null)
        {
            return Result<EventResponse>.Fail(validation);
        }

        var item = new Event
        {
            OrganizerId = organizerId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            StartsAt = request.StartsAt,
            EndsAt = request.EndsAt,
            VenueName = request.VenueName.Trim(),
            VenueAddress = request.VenueAddress.Trim()
        };

        db.Events.Add(item);
        await db.SaveChangesAsync(cancellationToken);
        return Result<EventResponse>.Ok(ToResponse(item));
    }

    public async Task<Result<EventResponse>> UpdateAsync(Guid userId, Guid eventId, EventRequest request, CancellationToken cancellationToken = default)
    {
        var item = await db.Events.Include(x => x.Organizer).SingleOrDefaultAsync(x => x.Id == eventId, cancellationToken);
        if (item?.Organizer?.OwnerUserId != userId)
        {
            return Result<EventResponse>.Fail("Event not found.");
        }

        var validation = Validate(request);
        if (validation is not null)
        {
            return Result<EventResponse>.Fail(validation);
        }

        item.Name = request.Name.Trim();
        item.Description = request.Description?.Trim();
        item.StartsAt = request.StartsAt;
        item.EndsAt = request.EndsAt;
        item.VenueName = request.VenueName.Trim();
        item.VenueAddress = request.VenueAddress.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return Result<EventResponse>.Ok(ToResponse(item));
    }

    public async Task<Result<EventResponse>> PublishAsync(Guid userId, Guid eventId, CancellationToken cancellationToken = default)
    {
        var item = await db.Events.Include(x => x.Organizer).SingleOrDefaultAsync(x => x.Id == eventId, cancellationToken);
        if (item?.Organizer?.OwnerUserId != userId)
        {
            return Result<EventResponse>.Fail("Event not found.");
        }

        item.Status = EventStatus.Published;
        await db.SaveChangesAsync(cancellationToken);
        return Result<EventResponse>.Ok(ToResponse(item));
    }

    public async Task<IReadOnlyCollection<EventResponse>> GetPublicEventsAsync(CancellationToken cancellationToken = default)
    {
        return await db.Events
            .Where(x => x.Status == EventStatus.Published && x.StartsAt >= DateTimeOffset.UtcNow.AddHours(-12))
            .OrderBy(x => x.StartsAt)
            .Select(x => ToResponse(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<EventResponse?> GetPublicEventAsync(Guid eventId, CancellationToken cancellationToken = default)
    {
        return await db.Events
            .Where(x => x.Id == eventId && x.Status == EventStatus.Published)
            .Select(x => ToResponse(x))
            .SingleOrDefaultAsync(cancellationToken);
    }

    private async Task<bool> OwnsOrganizerAsync(Guid userId, Guid organizerId, CancellationToken cancellationToken)
    {
        return await db.Organizers.AnyAsync(x => x.Id == organizerId && x.OwnerUserId == userId, cancellationToken);
    }

    private static string? Validate(EventRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.VenueName))
        {
            return "Event name and venue are required.";
        }

        if (request.EndsAt is not null && request.EndsAt <= request.StartsAt)
        {
            return "Event end date must be after start date.";
        }

        return null;
    }

    private static EventResponse ToResponse(Event item) =>
        new(item.Id, item.OrganizerId, item.Name, item.Description, item.StartsAt, item.EndsAt, item.VenueName, item.VenueAddress, item.Status);
}
