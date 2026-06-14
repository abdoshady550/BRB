namespace BRB.Application.Features.Bookings.CompleteBooking;

public sealed record CompleteBookingCommand(
    Guid BookingId,
    Guid BarberId) : ICommand<BookingActionResult>;
