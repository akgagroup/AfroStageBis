using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;
using Ticketing.Domain.Enums;

namespace Ticketing.Application.Services;

public sealed class TicketService(ITicketingDbContext db)
{
    public async Task<IReadOnlyCollection<TicketResponse>> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await db.Tickets
            .Include(x => x.Event)
            .Include(x => x.TicketType)
            .Where(x => x.OwnerUserId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => ToResponse(x))
            .ToListAsync(cancellationToken);
    }

    public async Task<Result<TicketResponse>> GetMineAsync(Guid userId, Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets
            .Include(x => x.Event)
            .Include(x => x.TicketType)
            .SingleOrDefaultAsync(x => x.Id == ticketId && x.OwnerUserId == userId, cancellationToken);

        return ticket is null
            ? Result<TicketResponse>.Fail("Ticket not found.")
            : Result<TicketResponse>.Ok(ToResponse(ticket));
    }

    public async Task<Result<TicketTransferResponse>> TransferAsync(Guid userId, Guid ticketId, TransferTicketRequest request, CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets.SingleOrDefaultAsync(x => x.Id == ticketId && x.OwnerUserId == userId, cancellationToken);
        if (ticket is null)
        {
            return Result<TicketTransferResponse>.Fail("Ticket not found.");
        }

        if (ticket.Status != TicketStatus.Valid)
        {
            return Result<TicketTransferResponse>.Fail("Only valid tickets can be transferred.");
        }

        if (await db.TicketTransfers.AnyAsync(x => x.TicketId == ticketId && x.Status == TicketTransferStatus.Pending, cancellationToken))
        {
            return Result<TicketTransferResponse>.Fail("A pending transfer already exists for this ticket.");
        }

        var transfer = new TicketTransfer
        {
            TicketId = ticket.Id,
            FromUserId = userId,
            ToEmail = request.ToEmail.Trim().ToLowerInvariant()
        };

        db.TicketTransfers.Add(transfer);
        await db.SaveChangesAsync(cancellationToken);
        return Result<TicketTransferResponse>.Ok(ToResponse(transfer));
    }

    public async Task<Result<TicketTransferResponse>> GetTransferAsync(Guid transferId, CancellationToken cancellationToken = default)
    {
        var transfer = await db.TicketTransfers.SingleOrDefaultAsync(x => x.Id == transferId, cancellationToken);
        return transfer is null
            ? Result<TicketTransferResponse>.Fail("Transfer not found.")
            : Result<TicketTransferResponse>.Ok(ToResponse(transfer));
    }

    public async Task<Result<TicketTransferResponse>> AcceptTransferAsync(Guid userId, Guid transferId, CancellationToken cancellationToken = default)
    {
        var user = await db.Users.SingleAsync(x => x.Id == userId, cancellationToken);
        var transfer = await db.TicketTransfers.Include(x => x.Ticket).SingleOrDefaultAsync(x => x.Id == transferId, cancellationToken);
        if (transfer?.Ticket is null)
        {
            return Result<TicketTransferResponse>.Fail("Transfer not found.");
        }

        if (transfer.Status != TicketTransferStatus.Pending || transfer.ExpiresAt <= DateTimeOffset.UtcNow)
        {
            transfer.Status = TicketTransferStatus.Expired;
            await db.SaveChangesAsync(cancellationToken);
            return Result<TicketTransferResponse>.Fail("Transfer is no longer available.");
        }

        if (!string.Equals(transfer.ToEmail, user.Email, StringComparison.OrdinalIgnoreCase))
        {
            return Result<TicketTransferResponse>.Fail("Transfer is not addressed to this user.");
        }

        transfer.Ticket.OwnerUserId = userId;
        transfer.Ticket.HolderEmail = user.Email;
        transfer.Ticket.HolderName = user.FullName;
        transfer.ToUserId = userId;
        transfer.Status = TicketTransferStatus.Accepted;
        transfer.AcceptedAt = DateTimeOffset.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return Result<TicketTransferResponse>.Ok(ToResponse(transfer));
    }

    public async Task<Result<TicketTransferResponse>> CancelTransferAsync(Guid userId, Guid transferId, CancellationToken cancellationToken = default)
    {
        var transfer = await db.TicketTransfers.SingleOrDefaultAsync(x => x.Id == transferId && x.FromUserId == userId, cancellationToken);
        if (transfer is null)
        {
            return Result<TicketTransferResponse>.Fail("Transfer not found.");
        }

        if (transfer.Status != TicketTransferStatus.Pending)
        {
            return Result<TicketTransferResponse>.Fail("Only pending transfers can be cancelled.");
        }

        transfer.Status = TicketTransferStatus.Cancelled;
        await db.SaveChangesAsync(cancellationToken);
        return Result<TicketTransferResponse>.Ok(ToResponse(transfer));
    }

    private static TicketResponse ToResponse(Ticket ticket) =>
        new(ticket.Id, ticket.EventId, ticket.Event?.Name ?? string.Empty, ticket.TicketType?.Name ?? string.Empty, ticket.HolderName, ticket.HolderEmail, ticket.UniqueCode, ticket.Status);

    private static TicketTransferResponse ToResponse(TicketTransfer transfer) =>
        new(transfer.Id, transfer.TicketId, transfer.ToEmail, transfer.Status, transfer.ExpiresAt);
}
