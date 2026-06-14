using BRB.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.CancelBooking;

public sealed class CancelBookingHandler : ICommandHandler<CancelBookingCommand, BookingActionResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CancelBookingHandler> _logger;

    public CancelBookingHandler(IApplicationDbContext context, ILogger<CancelBookingHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BookingActionResult> Handle(CancelBookingCommand command, CancellationToken ct)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, ct);

        if (booking is null)
            return new BookingActionResult(false, "Booking not found.", "NOT_FOUND");

        if (booking.CustomerId != command.UserId)
            return new BookingActionResult(false, "You can only cancel your own bookings.", "FORBIDDEN");

        try
        {
            booking.Cancel(command.Reason);
            await _context.SaveChangesAsync(ct);

            _logger.LogInformation("Booking {BookingId} cancelled by customer {UserId}", command.BookingId, command.UserId);
            return new BookingActionResult(true, null);
        }
        catch (InvalidOperationException ex)
        {
            return new BookingActionResult(false, ex.Message, "INVALID_STATE");
        }
    }
}
