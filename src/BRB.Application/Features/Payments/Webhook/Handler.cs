using BRB.Application.Common.Interfaces;
using BRB.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Payments.Webhook;

public sealed class PaymentWebhookHandler : ICommandHandler<PaymentWebhookCommand, WebhookResult>
{
    private readonly IApplicationDbContext _context;
    private readonly INotificationService _notifications;
    private readonly ILogger<PaymentWebhookHandler> _logger;

    public PaymentWebhookHandler(
        IApplicationDbContext context,
        INotificationService notifications,
        ILogger<PaymentWebhookHandler> logger)
    {
        _context = context;
        _notifications = notifications;
        _logger = logger;
    }

    public async Task<WebhookResult> Handle(PaymentWebhookCommand command, CancellationToken ct)
    {
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.GatewayReference == command.GatewayReference, ct);

        if (payment is null)
            return new WebhookResult(false, "Payment not found.");

        if (payment.Status != PaymentStatus.Pending)
        {
            _logger.LogWarning("Payment {PaymentId} already processed with status {Status}", payment.Id, payment.Status);
            return new WebhookResult(true, null);
        }

        switch (command.Status.ToLowerInvariant())
        {
            case "success":
            case "succeeded":
                payment.Succeed(command.GatewayReference, command.GatewayResponse);
                break;

            case "failed":
                payment.Fail(command.GatewayResponse);
                break;

            default:
                return new WebhookResult(false, $"Unknown status: {command.Status}");
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Payment {PaymentId} updated to {Status} via webhook.",
            payment.Id, command.Status);

        return new WebhookResult(true, null);
    }
}
