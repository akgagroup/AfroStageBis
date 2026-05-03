using Microsoft.EntityFrameworkCore;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;
using Ticketing.Domain.Entities;
using Ticketing.Domain.Enums;
using Ticketing.Infrastructure.Persistence;
using Ticketing.Infrastructure.Services;

namespace Ticketing.Tests;

public sealed class TicketingServiceTests
{
    [Fact]
    public void Secure_token_generation_and_hashing_are_stable_and_non_reversible()
    {
        var service = new TicketQrService();

        var token = service.GenerateSecureToken();
        var hash1 = service.HashToken(token);
        var hash2 = service.HashToken(token);

        Assert.NotEmpty(token);
        Assert.NotEqual(token, hash1);
        Assert.Equal(hash1, hash2);
        Assert.Equal(64, hash1.Length);
    }

    [Fact]
    public async Task Checkin_rejects_double_use()
    {
        await using var db = CreateDb();
        var ticket = SeedTicket(db);
        var service = new CheckInService(db, new TicketQrService());

        var first = await service.CheckInAsync(ticket.Id, null);
        var second = await service.CheckInAsync(ticket.Id, null);

        Assert.True(first.Succeeded);
        Assert.False(second.Succeeded);
        Assert.Single(db.CheckIns);
    }

    [Fact]
    public async Task Transfer_acceptance_changes_ticket_owner()
    {
        await using var db = CreateDb();
        var fromUser = new User { Email = "from@example.com", FullName = "From", PasswordHash = "hash" };
        var toUser = new User { Email = "to@example.com", FullName = "To User", PasswordHash = "hash" };
        db.Users.AddRange(fromUser, toUser);
        var ticket = SeedTicket(db, fromUser.Id);
        await db.SaveChangesAsync();

        var service = new TicketService(db);
        var transfer = await service.TransferAsync(fromUser.Id, ticket.Id, new TransferTicketRequest(toUser.Email));
        var accepted = await service.AcceptTransferAsync(toUser.Id, transfer.Value!.Id);

        Assert.True(accepted.Succeeded);
        Assert.Equal(TicketTransferStatus.Accepted, accepted.Value!.Status);
        Assert.Equal(toUser.Id, db.Tickets.Single(x => x.Id == ticket.Id).OwnerUserId);
    }

    [Fact]
    public async Task Ticket_lookup_enforces_owner()
    {
        await using var db = CreateDb();
        var owner = Guid.NewGuid();
        var other = Guid.NewGuid();
        var ticket = SeedTicket(db, owner);
        await db.SaveChangesAsync();

        var service = new TicketService(db);
        var ownerResult = await service.GetMineAsync(owner, ticket.Id);
        var otherResult = await service.GetMineAsync(other, ticket.Id);

        Assert.True(ownerResult.Succeeded);
        Assert.False(otherResult.Succeeded);
    }

    private static TicketingDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new TicketingDbContext(options);
    }

    private static Ticket SeedTicket(TicketingDbContext db, Guid? ownerUserId = null)
    {
        var ownerId = ownerUserId ?? Guid.NewGuid();
        if (!db.Users.Local.Any(x => x.Id == ownerId) && !db.Users.Any(x => x.Id == ownerId))
        {
            db.Users.Add(new User { Id = ownerId, Email = $"{ownerId:N}@example.com", FullName = "Owner", PasswordHash = "hash" });
        }

        var organizer = new Organizer { OwnerUserId = ownerId, Name = "Org" };
        var itemEvent = new Event
        {
            Organizer = organizer,
            Name = "Launch",
            StartsAt = DateTimeOffset.UtcNow.AddDays(7),
            VenueName = "Hall",
            VenueAddress = "1 Main"
        };
        var ticketType = new TicketType { Event = itemEvent, Name = "General", Price = 20, Capacity = 100 };
        var order = new Order { BuyerUserId = ownerId, TotalAmount = 20 };
        var orderItem = new OrderItem { Order = order, TicketType = ticketType, Quantity = 1, UnitPrice = 20, TotalPrice = 20 };
        var ticket = new Ticket
        {
            Event = itemEvent,
            TicketType = ticketType,
            OrderItem = orderItem,
            OwnerUserId = ownerId,
            HolderName = "Owner",
            HolderEmail = "owner@example.com",
            UniqueCode = $"TKT-{Guid.NewGuid():N}",
            SecureTokenHash = new TicketQrService().HashToken(Guid.NewGuid().ToString()),
            Status = TicketStatus.Valid
        };

        db.Tickets.Add(ticket);
        db.SaveChanges();
        return ticket;
    }
}
