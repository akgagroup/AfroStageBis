using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Route("api")]
public sealed class EventsController(EventService eventService, TicketTypeService ticketTypeService) : ApiControllerBase
{
    [HttpPut("events/{eventId:guid}")]
    [Authorize]
    public async Task<ActionResult> Update(Guid eventId, EventRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await eventService.UpdateAsync(CurrentUserId, eventId, request, cancellationToken));
    }

    [HttpPost("events/{eventId:guid}/publish")]
    [Authorize]
    public async Task<ActionResult> Publish(Guid eventId, CancellationToken cancellationToken)
    {
        return FromResult(await eventService.PublishAsync(CurrentUserId, eventId, cancellationToken));
    }

    [HttpGet("events/{eventId:guid}/ticket-types")]
    [Authorize]
    public async Task<ActionResult> TicketTypes(Guid eventId, CancellationToken cancellationToken)
    {
        return Ok(await ticketTypeService.GetForEventAsync(eventId, cancellationToken));
    }

    [HttpPost("events/{eventId:guid}/ticket-types")]
    [Authorize]
    public async Task<ActionResult> CreateTicketType(Guid eventId, TicketTypeRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await ticketTypeService.CreateAsync(CurrentUserId, eventId, request, cancellationToken));
    }

    [HttpGet("public/events")]
    [AllowAnonymous]
    public async Task<ActionResult> PublicEvents(CancellationToken cancellationToken)
    {
        return Ok(await eventService.GetPublicEventsAsync(cancellationToken));
    }

    [HttpGet("public/events/{eventId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult> PublicEvent(Guid eventId, CancellationToken cancellationToken)
    {
        var item = await eventService.GetPublicEventAsync(eventId, cancellationToken);
        return item is null ? NotFound() : Ok(item);
    }
}
