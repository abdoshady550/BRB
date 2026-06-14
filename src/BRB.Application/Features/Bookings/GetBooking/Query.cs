using BRB.Contracts.Responses;

namespace BRB.Application.Features.Bookings.GetBooking;

public sealed record GetBookingQuery(Guid BookingId) : IQuery<BookingResponse?>;
