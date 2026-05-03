using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;
using Ticketing.Domain.Enums;

namespace Ticketing.Application.Services;

public sealed class CheckInService(ITicketingDbContext db, ITicketQrService qrService)
{
    public async Task<Result<CheckInResponse>> ScanAsync(Guid? scannedByUserId, CheckInScanRequest request, CancellationToken cancellationToken = default)
    {
        var tokenHash = qrService.HashToken(request.Token);
        var ticket = await db.Tickets.SingleOrDefaultAsync(x => x.SecureTokenHash == tokenHash, cancellationToken);
        if (ticket is null)
        {
            return Result<CheckInResponse>.Fail("Ticket not found.");
        }

        return await CheckInAsync(ticket.Id, scannedByUserId, request.DeviceId, cancellationToken);
    }

    public async Task<Result<CheckInResponse>> CheckInAsync(Guid ticketId, Guid? scannedByUserId, string? deviceId = null, CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets.SingleOrDefaultAsync(x => x.Id == ticketId, cancellationToken);
        if (ticket is null)
        {
            return Result<CheckInResponse>.Fail("Ticket not found.");
        }

        if (ticket.Status != TicketStatus.Valid)
        {
            return Result<CheckInResponse>.Fail("Ticket has already been used or cancelled.");
        }

        ticket.Status = TicketStatus.Used;
        db.CheckIns.Add(new CheckIn
        {
            TicketId = ticket.Id,
            EventId = ticket.EventId,
            ScannedByUserId = scannedByUserId,
            DeviceId = deviceId
        });

        await db.SaveChangesAsync(cancellationToken);
        return Result<CheckInResponse>.Ok(new CheckInResponse(ticket.Id, true, "Check-in accepted."));
    }
}
