using BRB.Contracts.Responses;

namespace BRB.Application.Features.Bookings.ListBookings;

public sealed record ListBookingsQuery(
    Guid? UserId,
    Guid? BarberId,
    string? Status,
    int Page = 1,
    int PageSize = 20) : IQuery<PagedResponse<BookingResponse>>;
