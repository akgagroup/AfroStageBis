using Ticketing.Domain.Enums;

namespace Ticketing.Application.DTOs;

public sealed record EventRequest(
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    string VenueName,
    string VenueAddress);

public sealed record EventResponse(
    Guid Id,
    Guid OrganizerId,
    string Name,
    string? Description,
    DateTimeOffset StartsAt,
    DateTimeOffset? EndsAt,
    string VenueName,
    string VenueAddress,
    EventStatus Status);
