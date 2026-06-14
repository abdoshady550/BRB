namespace BRB.Application.Features.Bookings.ConfirmBooking;

public sealed record ConfirmBookingCommand(
    Guid BookingId,
    Guid BarberId,
    bool Accept) : ICommand<BookingActionResult>;
