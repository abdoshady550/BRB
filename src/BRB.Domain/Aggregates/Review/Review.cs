using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Review;

public sealed class Review : AggregateRoot
{
    public Guid BookingId { get; private set; }
    public Guid CustomerId { get; private set; }
    public Guid BarberId { get; private set; }
    public int Rating { get; private set; }
    public string? Comment { get; private set; }

    private Review() { }

    public Review(Guid bookingId, Guid customerId, Guid barberId, int rating, string? comment = null)
    {
        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.", nameof(rating));

        BookingId = bookingId;
        CustomerId = customerId;
        BarberId = barberId;
        Rating = rating;
        Comment = comment;
    }
}
