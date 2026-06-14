namespace BRB.Contracts.Requests;

public sealed record CreateReviewRequest(
    Guid BookingId,
    Guid BarberId,
    int Rating,
    string? Comment);
