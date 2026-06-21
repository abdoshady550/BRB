using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using BRB.Domain.Common.Enums;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.ListBookings;

public sealed class ListBookingsHandler : IQueryHandler<ListBookingsQuery, PagedResponse<BookingResponse>>
{
    private readonly IApplicationDbContext _context;

    public ListBookingsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResponse<BookingResponse>> Handle(ListBookingsQuery query, CancellationToken ct)
    {
        var q = _context.Bookings.AsQueryable();

        if (query.UserId.HasValue)
            q = q.Where(b => b.CustomerId == query.UserId.Value);
        if (query.BarberId.HasValue)
            q = q.Where(b => b.BarberId == query.BarberId.Value);
        if (!string.IsNullOrWhiteSpace(query.Status) && Enum.TryParse<BookingStatus>(query.Status, true, out var status))
            q = q.Where(b => b.Status == status);

        var totalCount = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(b => b.ScheduledAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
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
            .ToListAsync(ct);

        return new PagedResponse<BookingResponse>(
            items, totalCount, query.Page, query.PageSize,
            (int)Math.Ceiling(totalCount / (double)query.PageSize));
    }
}
