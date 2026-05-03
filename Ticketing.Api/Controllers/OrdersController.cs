using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ticketing.Application.Abstractions;
using Ticketing.Application.DTOs;
using Ticketing.Application.Services;

namespace Ticketing.Api.Controllers;

[Route("api/public")]
public sealed class OrdersController(OrderService orderService, IStripeWebhookValidator stripeWebhookValidator) : ApiControllerBase
{
    [HttpPost("orders/preview")]
    [AllowAnonymous]
    public async Task<ActionResult> Preview(OrderPreviewRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await orderService.PreviewAsync(request, cancellationToken));
    }

    [HttpPost("orders")]
    [Authorize]
    public async Task<ActionResult> Create(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        return FromResult(await orderService.CreateAsync(CurrentUserId, request, cancellationToken));
    }

    [HttpPost("payments/webhook")]
    [AllowAnonymous]
    public async Task<ActionResult> StripeWebhook(CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync(cancellationToken);
        var signature = Request.Headers["Stripe-Signature"].ToString();
        if (!stripeWebhookValidator.IsValid(payload, signature))
        {
            return Unauthorized(new { error = "Invalid Stripe signature." });
        }

        return Ok(new { received = true });
    }
}
