using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Authorize]
[Route("api/organizers")]
public sealed class OrganizersController(OrganizerService organizerService, EventService eventService) : ApiControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult> Me(CancellationToken cancellationToken)
    {
        var organizer = await organizerService.GetMineAsync(CurrentUserId, cancellationToken);
        return organizer is null ? NotFound(new { error = "Organizer not found." }) : Ok(organizer);
    }

    [HttpPost]
    public async Task<ActionResult> Create(OrganizerRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await organizerService.CreateAsync(CurrentUserId, request, cancellationToken));
    }

    [HttpGet("{organizerId:guid}/events")]
    public async Task<ActionResult> Events(Guid organizerId, CancellationToken cancellationToken)
    {
        return Ok(await eventService.GetOrganizerEventsAsync(CurrentUserId, organizerId, cancellationToken));
    }

    [HttpPost("{organizerId:guid}/events")]
    public async Task<ActionResult> CreateEvent(Guid organizerId, EventRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await eventService.CreateAsync(CurrentUserId, organizerId, request, cancellationToken));
    }
}
