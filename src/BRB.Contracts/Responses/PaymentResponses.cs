namespace BRB.Contracts.Responses;

public sealed record PaymentResponse(
    Guid Id,
    Guid BookingId,
    string Type,
    decimal Amount,
    string Status,
    string? GatewayReference,
    DateTime CreatedAt);

public sealed record PayoutResponse(
    Guid Id,
    Guid BarberId,
    Guid BookingId,
    decimal Amount,
    string Status,
    DateTime CreatedAt);
