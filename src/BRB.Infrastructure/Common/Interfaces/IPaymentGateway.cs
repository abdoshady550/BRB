namespace BRB.Application.Common.Interfaces;

public sealed record PaymentRequest(
    decimal Amount,
    string Currency,
    string? CustomerEmail = null,
    string? CustomerPhone = null,
    string? Description = null,
    string? IdempotencyKey = null);

public sealed record PaymentResult(
    bool IsSuccess,
    string? GatewayReference,
    string? PaymentUrl,
    string? ErrorMessage);

public sealed record RefundRequest(
    string GatewayReference,
    decimal Amount);

public sealed record RefundResult(
    bool IsSuccess,
    string? GatewayReference,
    string? ErrorMessage);

public interface IPaymentGateway
{
    Task<PaymentResult> CreatePaymentAsync(PaymentRequest request, CancellationToken ct = default);
    Task<PaymentResult> VerifyPaymentAsync(string gatewayReference, CancellationToken ct = default);
    Task<RefundResult> RefundAsync(RefundRequest request, CancellationToken ct = default);
}
