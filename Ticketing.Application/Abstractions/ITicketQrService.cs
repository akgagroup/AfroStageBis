namespace Ticketing.Application.Abstractions;

public interface ITicketQrService
{
    string GenerateSecureToken();
    string HashToken(string token);
    byte[] GenerateQrCode(string token);
}
