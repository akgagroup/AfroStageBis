namespace Ticketing.Application.Abstractions;

public interface ITicketPdfService
{
    Task<byte[]> GenerateTicketPdfAsync(Guid ticketId, CancellationToken cancellationToken = default);
}
