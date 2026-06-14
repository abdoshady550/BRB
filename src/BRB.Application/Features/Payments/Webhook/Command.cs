namespace BRB.Application.Features.Payments.Webhook;

public sealed record PaymentWebhookCommand(
    string GatewayReference,
    string Status,
    string? GatewayResponse,
    string? Signature) : ICommand<WebhookResult>;

public sealed record WebhookResult(bool IsSuccess, string? Error);
