using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Abstractions;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Authorize]
[Route("api/users/me/tickets")]
public sealed class UserTicketsController(TicketService ticketService, ITicketPdfService pdfService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult> Mine(CancellationToken cancellationToken)
    {
        return Ok(await ticketService.GetMineAsync(CurrentUserId, cancellationToken));
    }

    [HttpGet("{ticketId:guid}")]
    public async Task<ActionResult> Get(Guid ticketId, CancellationToken cancellationToken)
    {
        return FromResult(await ticketService.GetMineAsync(CurrentUserId, ticketId, cancellationToken));
    }

    [HttpGet("{ticketId:guid}/pdf")]
    public async Task<ActionResult> Pdf(Guid ticketId, CancellationToken cancellationToken)
    {
        var ownership = await ticketService.GetMineAsync(CurrentUserId, ticketId, cancellationToken);
        if (!ownership.Succeeded)
        {
            return NotFound(new { error = "Ticket not found." });
        }

        var pdf = await pdfService.GenerateTicketPdfAsync(ticketId, cancellationToken);
        return File(pdf, "application/pdf", $"{ownership.Value!.UniqueCode}.pdf");
    }

    [HttpPost("{ticketId:guid}/transfer")]
    public async Task<ActionResult> Transfer(Guid ticketId, TransferTicketRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await ticketService.TransferAsync(CurrentUserId, ticketId, request, cancellationToken));
    }
}
