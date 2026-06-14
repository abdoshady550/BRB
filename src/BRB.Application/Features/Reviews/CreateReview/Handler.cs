using BRB.Application.Common.Interfaces;
using BRB.Domain.Aggregates.Review;
using BRB.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Reviews.CreateReview;

public sealed class CreateReviewHandler : ICommandHandler<CreateReviewCommand, ReviewResult>
{
    private readonly IApplicationDbContext _context;

    public CreateReviewHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ReviewResult> Handle(CreateReviewCommand command, CancellationToken ct)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, ct);

        if (booking is null)
            return new ReviewResult(false, null, "Booking not found.");

        if (booking.Status != BookingStatus.Completed)
            return new ReviewResult(false, null, "Can only review completed bookings.");

        if (booking.CustomerId != command.CustomerId)
            return new ReviewResult(false, null, "You can only review your own bookings.");

        var existingReview = await _context.Reviews
            .AnyAsync(r => r.BookingId == command.BookingId, ct);

        if (existingReview)
            return new ReviewResult(false, null, "This booking has already been reviewed.");

        var review = new Review(command.BookingId, command.CustomerId, command.BarberId, command.Rating, command.Comment);
        _context.Reviews.Add(review);

        var barber = await _context.BarberProfiles
            .FirstOrDefaultAsync(b => b.Id == command.BarberId, ct);

        if (barber is not null)
        {
            var newCount = barber.RatingCount + 1;
            var newAverage = ((barber.RatingAverage * barber.RatingCount) + command.Rating) / newCount;
            barber.UpdateRating(Math.Round(newAverage, 2), newCount);
        }

        await _context.SaveChangesAsync(ct);

        return new ReviewResult(true, review.Id, null);
    }
}
