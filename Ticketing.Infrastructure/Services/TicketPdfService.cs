using System.Text;
using Microsoft.EntityFrameworkCore;
using Ticketing.Application.Abstractions;
using Ticketing.Infrastructure.Persistence;

namespace Ticketing.Infrastructure.Services;

public sealed class TicketPdfService(TicketingDbContext db) : ITicketPdfService
{
    public async Task<byte[]> GenerateTicketPdfAsync(Guid ticketId, CancellationToken cancellationToken = default)
    {
        var ticket = await db.Tickets
            .Include(x => x.Event)!.ThenInclude(x => x!.Organizer)
            .Include(x => x.TicketType)
            .Include(x => x.OwnerUser)
            .SingleAsync(x => x.Id == ticketId, cancellationToken);

        var lines = new[]
        {
            "%PDF-1.4",
            "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj",
            "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj",
            "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >> endobj",
            "5 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj"
        };

        var text = string.Join("\\n", new[]
        {
            $"Organizer: {ticket.Event?.Organizer?.Name}",
            $"Logo: {ticket.Event?.Organizer?.LogoUrl ?? "N/A"}",
            $"Event: {ticket.Event?.Name}",
            $"Date: {ticket.Event?.StartsAt:yyyy-MM-dd HH:mm}",
            $"Venue: {ticket.Event?.VenueName} - {ticket.Event?.VenueAddress}",
            $"Ticket type: {ticket.TicketType?.Name}",
            $"Holder: {ticket.HolderName}",
            $"Email: {ticket.HolderEmail}",
            $"QR token hash: {ticket.SecureTokenHash}",
            $"Readable code: {ticket.UniqueCode}",
            "Ce billet est valable pour une seule entree."
        });

        var content = $"BT /F1 14 Tf 50 780 Td ({EscapePdf(text)}) Tj ET";
        var stream = $"4 0 obj << /Length {content.Length} >> stream\n{content}\nendstream endobj";
        var body = string.Join('\n', lines.Append(stream));
        var trailer = "\ntrailer << /Root 1 0 R >>\n%%EOF";
        return Encoding.ASCII.GetBytes(body + trailer);
    }

    private static string EscapePdf(string value)
    {
        return value.Replace("\\", "\\\\", StringComparison.Ordinal)
            .Replace("(", "\\(", StringComparison.Ordinal)
            .Replace(")", "\\)", StringComparison.Ordinal)
            .Replace("\n", "\\n", StringComparison.Ordinal);
    }
}
