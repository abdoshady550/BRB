namespace BRB.Contracts.Requests;

public sealed record TopUpWalletRequest(
    decimal Amount,
    string PaymentMethod,
    string? IdempotencyKey);
