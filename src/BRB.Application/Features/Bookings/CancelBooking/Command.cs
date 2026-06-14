namespace BRB.Application.Features.Bookings.CancelBooking;

public sealed record CancelBookingCommand(
    Guid BookingId,
    Guid UserId,
    string? Reason) : ICommand<BookingActionResult>;
