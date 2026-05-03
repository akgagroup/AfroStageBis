using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Ticketing.Application.Abstractions;
using Ticketing.Infrastructure.Persistence;
using Ticketing.Infrastructure.Services;

namespace Ticketing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TicketingDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("Ticketing")));

        services.AddScoped<ITicketingDbContext>(provider => provider.GetRequiredService<TicketingDbContext>());
        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<ITicketQrService, TicketQrService>();
        services.AddScoped<ITicketPdfService, TicketPdfService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IStripeWebhookValidator, StripeWebhookValidator>();
        return services;
    }
}
