using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Mapster;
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
            .ProjectToType<BookingResponse>()
            .FirstOrDefaultAsync(b => b.Id == query.BookingId, ct);

        return booking;
    }
}
