namespace Ticketing.Domain.Entities;

public sealed class Organizer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerUserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

    public User? OwnerUser { get; set; }
    public ICollection<Event> Events { get; set; } = new List<Event>();
}
