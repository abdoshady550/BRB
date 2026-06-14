using BRB.Application.Common.Interfaces;
using BRB.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.CompleteBooking;

public sealed class CompleteBookingHandler : ICommandHandler<CompleteBookingCommand, BookingActionResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<CompleteBookingHandler> _logger;

    public CompleteBookingHandler(IApplicationDbContext context, ILogger<CompleteBookingHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<BookingActionResult> Handle(CompleteBookingCommand command, CancellationToken ct)
    {
        var booking = await _context.Bookings
            .FirstOrDefaultAsync(b => b.Id == command.BookingId, ct);

        if (booking is null)
            return new BookingActionResult(false, "Booking not found.", "NOT_FOUND");

        if (booking.BarberId != command.BarberId)
            return new BookingActionResult(false, "Forbidden.", "FORBIDDEN");

        try
        {
            booking.Complete();

            if (booking.Type == BookingType.InShop)
            {
                var wallet = await _context.Wallets
                    .FirstOrDefaultAsync(w => w.BarberProfileId == booking.BarberId, ct);

                if (wallet is not null)
                {
                    wallet.Debit(booking.CommissionAmount, TransactionType.CommissionDebit, booking.Id);
                }
            }

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation(
                "Booking {BookingId} completed. Commission {Commission} processed.",
                booking.Id, booking.CommissionAmount);

            return new BookingActionResult(true, null);
        }
        catch (InvalidOperationException ex)
        {
            return new BookingActionResult(false, ex.Message, "INVALID_STATE");
        }
    }
}
