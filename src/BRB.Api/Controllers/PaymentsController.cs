using BRB.Application.Features.Payments.Webhook;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BRB.Api.Controllers;

public sealed class PaymentsController : BaseController
{
    private readonly IMessageBus _bus;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(IMessageBus bus, ILogger<PaymentsController> logger)
    {
        _bus = bus;
        _logger = logger;
    }

    [HttpPost("webhook/kashier")]
    [AllowAnonymous]
    public async Task<IActionResult> KashierWebhook([FromBody] object payload, CancellationToken ct)
    {
        _logger.LogInformation("Kashier webhook received: {Payload}", payload);

        // Parse webhook payload and process
        // This is a simplified example - actual implementation would validate HMAC signature
        var command = new PaymentWebhookCommand(
            GatewayReference: string.Empty, // extract from payload
            Status: string.Empty, // extract from payload
            GatewayResponse: payload.ToString(),
            Signature: null);

        var result = await _bus.InvokeAsync<WebhookResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!);

        return Ok(new { received = true });
    }
}
