using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.GetBooking;

public sealed class GetBookingHandler : IQueryHandler<GetBookingQuery, BookingResponse?>
{
    private readonly IApplicationDbContext _context;

    public GetBookingHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponse?> Handle(GetBookingQuery query, CancellationToken ct)
    {
        var booking = await _context.Bookings
            .Where(b => b.Id == query.BookingId)
            .Select(b => new BookingResponse(
                b.Id,
                b.CustomerId,
                b.BarberId,
                b.BarberProfile != null ? b.BarberProfile.ShopName : string.Empty,
                b.ServiceId,
                b.Service != null ? b.Service.Name : string.Empty,
                b.Type.ToString(),
                b.ScheduledAt,
                b.Status.ToString(),
                b.Price,
                b.CommissionAmount,
                b.CancellationReason,
                b.CreatedAtUtc))
            .FirstOrDefaultAsync(ct);

        return booking;
    }
}
