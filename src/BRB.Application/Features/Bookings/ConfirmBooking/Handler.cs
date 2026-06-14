using BRB.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.ConfirmBooking;

public sealed class ConfirmBookingHandler : ICommandHandler<ConfirmBookingCommand, BookingActionResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<ConfirmBookingHandler> _logger;

    public ConfirmBookingHandler(IApplicationDbContext context, ILogger<ConfirmBookingHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BookingActionResult> Handle(ConfirmBookingCommand command, CancellationToken ct)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, ct);

        if (booking is null)
            return new BookingActionResult(false, "Booking not found.", "NOT_FOUND");

        if (booking.BarberId != command.BarberId)
            return new BookingActionResult(false, "You can only manage your own bookings.", "FORBIDDEN");

        try
        {
            if (command.Accept)
                booking.Confirm();
            else
                booking.Reject();

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Booking {BookingId} {Action} by barber {BarberId}",
                command.BookingId, command.Accept ? "confirmed" : "rejected", command.BarberId);

            return new BookingActionResult(true, null);
        }
        catch (InvalidOperationException ex)
        {
            return new BookingActionResult(false, ex.Message, "INVALID_STATE");
        }
    }
}
