using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ticketing.Infrastructure.Persistence;

public sealed class TicketingDbContextFactory : IDesignTimeDbContextFactory<TicketingDbContext>
{
    public TicketingDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseSqlServer("Server=localhost,1433;Database=Ticketing;User Id=sa;Password=Your_password123;TrustServerCertificate=True")
            .Options;

        return new TicketingDbContext(options);
    }
}
