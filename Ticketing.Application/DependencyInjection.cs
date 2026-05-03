using Microsoft.Extensions.DependencyInjection;
using Ticketing.Application.Services;

namespace Ticketing.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AuthService>();
        services.AddScoped<OrganizerService>();
        services.AddScoped<EventService>();
        services.AddScoped<TicketTypeService>();
        services.AddScoped<OrderService>();
        services.AddScoped<TicketService>();
        services.AddScoped<CheckInService>();
        return services;
    }
}
