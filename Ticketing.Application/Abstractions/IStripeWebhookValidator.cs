namespace Ticketing.Application.Abstractions;

public interface IStripeWebhookValidator
{
    bool IsValid(string payload, string? signature);
}
