using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Domain.Entities;

namespace Ticketing.Infrastructure.Persistence;

public sealed class TicketingDbContext(DbContextOptions<TicketingDbContext> options) : DbContext(options), ITicketingDbContext
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Organizer> Organizers => Set<Organizer>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<TicketType> TicketTypes => Set<TicketType>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketTransfer> TicketTransfers => Set<TicketTransfer>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.PasswordHash).HasMaxLength(500).IsRequired();
        });

        modelBuilder.Entity<Organizer>(entity =>
        {
            entity.HasIndex(x => x.OwnerUserId).IsUnique();
            entity.Property(x => x.Name).HasMaxLength(200).IsRequired();
            entity.Property(x => x.LogoUrl).HasMaxLength(1000);
            entity.HasOne(x => x.OwnerUser).WithOne(x => x.Organizer).HasForeignKey<Organizer>(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Event>(entity =>
        {
            entity.HasIndex(x => new { x.OrganizerId, x.Status });
            entity.HasIndex(x => x.StartsAt);
            entity.Property(x => x.Name).HasMaxLength(250).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(4000);
            entity.Property(x => x.VenueName).HasMaxLength(250).IsRequired();
            entity.Property(x => x.VenueAddress).HasMaxLength(500).IsRequired();
            entity.HasOne(x => x.Organizer).WithMany(x => x.Events).HasForeignKey(x => x.OrganizerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TicketType>(entity =>
        {
            entity.HasIndex(x => new { x.EventId, x.IsActive });
            entity.Property(x => x.Name).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            entity.Property(x => x.Price).HasPrecision(12, 2);
            entity.HasOne(x => x.Event).WithMany(x => x.TicketTypes).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasIndex(x => x.BuyerUserId);
            entity.HasIndex(x => x.StripeCheckoutSessionId).IsUnique().HasFilter("[StripeCheckoutSessionId] IS NOT NULL");
            entity.Property(x => x.TotalAmount).HasPrecision(12, 2);
            entity.Property(x => x.Currency).HasMaxLength(3).IsRequired();
            entity.Property(x => x.StripeCheckoutSessionId).HasMaxLength(200);
            entity.HasOne(x => x.BuyerUser).WithMany().HasForeignKey(x => x.BuyerUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(x => x.UnitPrice).HasPrecision(12, 2);
            entity.Property(x => x.TotalPrice).HasPrecision(12, 2);
            entity.HasOne(x => x.Order).WithMany(x => x.Items).HasForeignKey(x => x.OrderId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.TicketType).WithMany(x => x.OrderItems).HasForeignKey(x => x.TicketTypeId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasIndex(x => x.UniqueCode).IsUnique();
            entity.HasIndex(x => x.SecureTokenHash).IsUnique();
            entity.HasIndex(x => new { x.OwnerUserId, x.Status });
            entity.HasIndex(x => new { x.EventId, x.Status });
            entity.Property(x => x.HolderName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.HolderEmail).HasMaxLength(320).IsRequired();
            entity.Property(x => x.UniqueCode).HasMaxLength(64).IsRequired();
            entity.Property(x => x.SecureTokenHash).HasMaxLength(128).IsRequired();
            entity.HasOne(x => x.Event).WithMany(x => x.Tickets).HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.TicketType).WithMany(x => x.Tickets).HasForeignKey(x => x.TicketTypeId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.OrderItem).WithMany(x => x.Tickets).HasForeignKey(x => x.OrderItemId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.OwnerUser).WithMany(x => x.Tickets).HasForeignKey(x => x.OwnerUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TicketTransfer>(entity =>
        {
            entity.HasIndex(x => new { x.TicketId, x.Status });
            entity.HasIndex(x => x.ToEmail);
            entity.Property(x => x.ToEmail).HasMaxLength(320).IsRequired();
            entity.HasOne(x => x.Ticket).WithMany(x => x.Transfers).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.FromUser).WithMany().HasForeignKey(x => x.FromUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ToUser).WithMany().HasForeignKey(x => x.ToUserId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CheckIn>(entity =>
        {
            entity.HasIndex(x => x.TicketId).IsUnique();
            entity.HasIndex(x => new { x.EventId, x.CheckedInAt });
            entity.Property(x => x.DeviceId).HasMaxLength(100);
            entity.HasOne(x => x.Ticket).WithMany(x => x.CheckIns).HasForeignKey(x => x.TicketId).OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(x => x.Event).WithMany().HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.ScannedByUser).WithMany().HasForeignKey(x => x.ScannedByUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
