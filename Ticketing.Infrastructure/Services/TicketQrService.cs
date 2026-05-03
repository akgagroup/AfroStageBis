using System.Security.Cryptography;
using System.Text;
using Ticketing.Application.Abstractions;

namespace Ticketing.Infrastructure.Services;

public sealed class TicketQrService : ITicketQrService
{
    public string GenerateSecureToken()
    {
        return Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
            .Replace("+", "-", StringComparison.Ordinal)
            .Replace("/", "_", StringComparison.Ordinal)
            .TrimEnd('=');
    }

    public string HashToken(string token)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(token));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }

    public byte[] GenerateQrCode(string token)
    {
        var hash = HashToken(token);
        var sb = new StringBuilder();
        sb.Append("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"220\" height=\"220\" viewBox=\"0 0 220 220\"><rect width=\"220\" height=\"220\" fill=\"white\"/>");
        for (var i = 0; i < hash.Length; i++)
        {
            var value = Convert.ToInt32(hash[i].ToString(), 16);
            var x = 20 + i % 16 * 11;
            var y = 20 + i / 16 * 22;
            if (value % 2 == 0)
            {
                sb.Append($"<rect x=\"{x}\" y=\"{y}\" width=\"10\" height=\"10\" fill=\"black\"/>");
            }
        }

        sb.Append("</svg>");
        return Encoding.UTF8.GetBytes(sb.ToString());
    }
}
