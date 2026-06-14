namespace BRB.Contracts.Responses;

public sealed record WalletResponse(
    Guid Id,
    Guid BarberProfileId,
    decimal Balance,
    string Currency);

public sealed record WalletTransactionResponse(
    Guid Id,
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    Guid ReferenceId,
    DateTime CreatedAt);

public sealed record TopUpResponse(
    Guid PaymentId,
    string? PaymentUrl,
    decimal Amount);
