using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Authorize]
[Route("api/checkin")]
public sealed class CheckInController(CheckInService checkInService) : ApiControllerBase
{
    [HttpPost("scan")]
    [EnableRateLimiting("checkin-scan")]
    public async Task<ActionResult> Scan(CheckInScanRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await checkInService.ScanAsync(CurrentUserId, request, cancellationToken));
    }

    [HttpPost("{ticketId:guid}")]
    public async Task<ActionResult> CheckIn(Guid ticketId, CancellationToken cancellationToken)
    {
        return FromResult(await checkInService.CheckInAsync(ticketId, CurrentUserId, cancellationToken: cancellationToken));
    }
}
