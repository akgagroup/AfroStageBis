using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Route("api/ticket-transfers")]
public sealed class TicketTransfersController(TicketService ticketService) : ApiControllerBase
{
    [HttpGet("{transferId:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult> Get(Guid transferId, CancellationToken cancellationToken)
    {
        return FromResult(await ticketService.GetTransferAsync(transferId, cancellationToken));
    }

    [HttpPost("{transferId:guid}/accept")]
    [Authorize]
    public async Task<ActionResult> Accept(Guid transferId, CancellationToken cancellationToken)
    {
        return FromResult(await ticketService.AcceptTransferAsync(CurrentUserId, transferId, cancellationToken));
    }

    [HttpPost("{transferId:guid}/cancel")]
    [Authorize]
    public async Task<ActionResult> Cancel(Guid transferId, CancellationToken cancellationToken)
    {
        return FromResult(await ticketService.CancelTransferAsync(CurrentUserId, transferId, cancellationToken));
    }
}
