using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Authorize]
[Route("api/ticket-types")]
public sealed class TicketTypesController(TicketTypeService ticketTypeService) : ApiControllerBase
{
    [HttpPut("{ticketTypeId:guid}")]
    public async Task<ActionResult> Update(Guid ticketTypeId, TicketTypeRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await ticketTypeService.UpdateAsync(CurrentUserId, ticketTypeId, request, cancellationToken));
    }
}
