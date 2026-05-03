using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Ticketing.BlazorBackOffice.Services;

public sealed class BackOfficeApiClient(HttpClient http)
{
    private string? token;

    public bool IsAuthenticated => !string.IsNullOrWhiteSpace(token);

    public async Task<bool> LoginAsync(string email, string password)
    {
        var response = await http.PostAsJsonAsync("/api/auth/login", new { email, password });
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var auth = await response.Content.ReadFromJsonAsync<AuthDto>();
        token = auth?.Token;
        http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return IsAuthenticated;
    }

    public async Task<OrganizerDto?> GetOrganizerAsync()
    {
        return await TryGetAsync<OrganizerDto>("/api/organizers/me");
    }

    public async Task<IReadOnlyCollection<EventDto>> GetEventsAsync(Guid organizerId)
    {
        return await TryGetAsync<List<EventDto>>($"/api/organizers/{organizerId}/events") ?? [];
    }

    public async Task<EventDto?> CreateEventAsync(Guid organizerId, EventEditModel model)
    {
        var response = await http.PostAsJsonAsync($"/api/organizers/{organizerId}/events", model);
        return await ReadOrDefault<EventDto>(response);
    }

    public async Task<EventDto?> UpdateEventAsync(Guid eventId, EventEditModel model)
    {
        var response = await http.PutAsJsonAsync($"/api/events/{eventId}", model);
        return await ReadOrDefault<EventDto>(response);
    }

    public async Task PublishEventAsync(Guid eventId)
    {
        await http.PostAsync($"/api/events/{eventId}/publish", null);
    }

    public async Task<IReadOnlyCollection<TicketTypeDto>> GetTicketTypesAsync(Guid eventId)
    {
        return await TryGetAsync<List<TicketTypeDto>>($"/api/events/{eventId}/ticket-types") ?? [];
    }

    public async Task CreateTicketTypeAsync(Guid eventId, TicketTypeEditModel model)
    {
        await http.PostAsJsonAsync($"/api/events/{eventId}/ticket-types", model);
    }

    public async Task<bool> ScanAsync(string token)
    {
        var response = await http.PostAsJsonAsync("/api/checkin/scan", new { token, deviceId = "backoffice" });
        return response.IsSuccessStatusCode;
    }

    private async Task<T?> TryGetAsync<T>(string url)
    {
        try
        {
            return await http.GetFromJsonAsync<T>(url);
        }
        catch
        {
            return default;
        }
    }

    private static async Task<T?> ReadOrDefault<T>(HttpResponseMessage response)
    {
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<T>() : default;
    }
}

public sealed record AuthDto(Guid UserId, string Email, string FullName, string Token);
public sealed record OrganizerDto(Guid Id, string Name, string? LogoUrl);
public sealed record EventDto(Guid Id, Guid OrganizerId, string Name, string? Description, DateTimeOffset StartsAt, DateTimeOffset? EndsAt, string VenueName, string VenueAddress, string Status);
public sealed record TicketTypeDto(Guid Id, Guid EventId, string Name, string? Description, decimal Price, string Currency, int Capacity, int SoldQuantity, bool IsActive);

public sealed class EventEditModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTimeOffset StartsAt { get; set; } = DateTimeOffset.UtcNow.AddDays(14);
    public DateTimeOffset? EndsAt { get; set; }
    public string VenueName { get; set; } = string.Empty;
    public string VenueAddress { get; set; } = string.Empty;
}

public sealed class TicketTypeEditModel
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; } = "EUR";
    public int Capacity { get; set; } = 100;
    public bool IsActive { get; set; } = true;
}
