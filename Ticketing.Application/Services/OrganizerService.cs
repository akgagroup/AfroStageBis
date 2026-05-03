using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Application.Common;
using Ticketing.Application.DTOs;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Services;

public sealed class OrganizerService(ITicketingDbContext db)
{
    public async Task<OrganizerResponse?> GetMineAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await db.Organizers
            .Where(x => x.OwnerUserId == userId)
            .Select(x => new OrganizerResponse(x.Id, x.Name, x.LogoUrl))
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task<Result<OrganizerResponse>> CreateAsync(Guid userId, OrganizerRequest request, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<OrganizerResponse>.Fail("Organizer name is required.");
        }

        if (await db.Organizers.AnyAsync(x => x.OwnerUserId == userId, cancellationToken))
        {
            return Result<OrganizerResponse>.Fail("User already owns an organizer.");
        }

        var organizer = new Organizer
        {
            OwnerUserId = userId,
            Name = request.Name.Trim(),
            LogoUrl = string.IsNullOrWhiteSpace(request.LogoUrl) ? null : request.LogoUrl.Trim()
        };

        db.Organizers.Add(organizer);
        await db.SaveChangesAsync(cancellationToken);
        return Result<OrganizerResponse>.Ok(new OrganizerResponse(organizer.Id, organizer.Name, organizer.LogoUrl));
    }
}
