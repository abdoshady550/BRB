namespace BRB.Application.Features.Wallet.TopUp;

public sealed record TopUpWalletCommand(
    Guid BarberId,
    decimal Amount,
    string PaymentMethod,
    string? IdempotencyKey) : ICommand<TopUpResult>;

public sealed record TopUpResult(
    bool IsSuccess,
    Guid? PaymentId,
    string? PaymentUrl,
    string? Error);
