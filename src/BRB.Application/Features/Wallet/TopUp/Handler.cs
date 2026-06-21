using BRB.Application.Common.Interfaces;
using Payment = BRB.Domain.Aggregates.Payment.Payment;
using BRB.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Wallet.TopUp;

public sealed class TopUpWalletHandler : ICommandHandler<TopUpWalletCommand, TopUpResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IPaymentGateway _paymentGateway;
    private readonly ILogger<TopUpWalletHandler> _logger;

    public TopUpWalletHandler(
        IApplicationDbContext context,
        IPaymentGateway paymentGateway,
        ILogger<TopUpWalletHandler> logger)
    {
        _context = context;
        _paymentGateway = paymentGateway;
        _logger = logger;
    }

    public async Task<TopUpResult> Handle(TopUpWalletCommand command, CancellationToken ct)
    {
        var wallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.BarberProfileId == command.BarberId, ct);

        if (wallet is null)
            return new TopUpResult(false, null, null, "Wallet not found.");

        if (command.Amount <= 0)
            return new TopUpResult(false, null, null, "Amount must be positive.");

        var payment = new Payment(
            Guid.Empty,
            command.Amount,
            PaymentType.WalletTopUp,
            command.PaymentMethod);

        _context.Payments.Add(payment);

        var paymentRequest = new PaymentRequest(
            command.Amount,
            "EGP",
            Description: $"Wallet top-up for barber {command.BarberId}",
            IdempotencyKey: command.IdempotencyKey);

        var paymentResult = await _paymentGateway.CreatePaymentAsync(paymentRequest, ct);

        if (!paymentResult.IsSuccess)
        {
            payment.Fail(paymentResult.ErrorMessage);
            await _context.SaveChangesAsync(ct);
            return new TopUpResult(false, null, null, paymentResult.ErrorMessage);
        }

        payment.Succeed(paymentResult.GatewayReference!);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("Wallet top-up initiated: {PaymentId}, Amount: {Amount}", payment.Id, command.Amount);

        return new TopUpResult(true, payment.Id, paymentResult.PaymentUrl, null);
    }
}
