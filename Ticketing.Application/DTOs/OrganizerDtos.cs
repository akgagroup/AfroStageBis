namespace Ticketing.Application.DTOs;

public sealed record OrganizerRequest(string Name, string? LogoUrl);
public sealed record OrganizerResponse(Guid Id, string Name, string? LogoUrl);
