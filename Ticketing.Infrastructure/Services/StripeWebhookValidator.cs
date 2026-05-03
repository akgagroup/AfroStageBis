using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Ticketing.Application.Abstractions;

namespace Ticketing.Infrastructure.Services;

public sealed class StripeWebhookValidator(IConfiguration configuration) : IStripeWebhookValidator
{
    public bool IsValid(string payload, string? signature)
    {
        var secret = configuration["Stripe:WebhookSecret"];
        if (string.IsNullOrWhiteSpace(secret))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(signature))
        {
            return false;
        }

        var computed = Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(secret), Encoding.UTF8.GetBytes(payload))).ToLowerInvariant();
        return signature.Contains(computed, StringComparison.OrdinalIgnoreCase);
    }
}
