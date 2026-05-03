using Microsoft.EntityFrameworkCore;
using Ticketing.Domain.Entities;

namespace Ticketing.Application.Abstractions;

public interface ITicketingDbContext
{
    DbSet<User> Users { get; }
    DbSet<Organizer> Organizers { get; }
    DbSet<Event> Events { get; }
    DbSet<TicketType> TicketTypes { get; }
    DbSet<Order> Orders { get; }
    DbSet<OrderItem> OrderItems { get; }
    DbSet<Ticket> Tickets { get; }
    DbSet<TicketTransfer> TicketTransfers { get; }
    DbSet<CheckIn> CheckIns { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
