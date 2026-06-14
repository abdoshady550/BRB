using BRB.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace BRB.Infrastructure.Payment;

public sealed class KashierPaymentGateway : IPaymentGateway
{
    private readonly ILogger<KashierPaymentGateway> _logger;

    public KashierPaymentGateway(ILogger<KashierPaymentGateway> logger)
    {
        _logger = logger;
    }

    public async Task<PaymentResult> CreatePaymentAsync(PaymentRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Creating Kashier payment for {Amount} {Currency}", request.Amount, request.Currency);
        await Task.Delay(100, ct);
        return new PaymentResult(true, $"KSH-{Guid.NewGuid():N}", "https://checkout.kashier.io/pay/...", null);
    }

    public async Task<PaymentResult> VerifyPaymentAsync(string gatewayReference, CancellationToken ct = default)
    {
        _logger.LogInformation("Verifying Kashier payment {Reference}", gatewayReference);
        await Task.Delay(100, ct);
        return new PaymentResult(true, gatewayReference, null, null);
    }

    public async Task<RefundResult> RefundAsync(RefundRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Refunding Kashier payment {Reference}: {Amount}", request.GatewayReference, request.Amount);
        await Task.Delay(100, ct);
        return new RefundResult(true, $"RF-{Guid.NewGuid():N}", null);
    }
}
