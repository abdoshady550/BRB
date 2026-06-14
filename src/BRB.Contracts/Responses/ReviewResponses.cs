namespace BRB.Contracts.Responses;

public sealed record ReviewResponse(
    Guid Id,
    Guid BookingId,
    Guid CustomerId,
    string CustomerName,
    Guid BarberId,
    int Rating,
    string? Comment,
    DateTime CreatedAt);
