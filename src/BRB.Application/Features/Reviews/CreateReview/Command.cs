namespace BRB.Application.Features.Reviews.CreateReview;

public sealed record CreateReviewCommand(
    Guid BookingId,
    Guid CustomerId,
    Guid BarberId,
    int Rating,
    string? Comment) : ICommand<ReviewResult>;

public sealed record ReviewResult(bool IsSuccess, Guid? ReviewId, string? Error);
