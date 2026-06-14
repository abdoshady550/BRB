namespace BRB.Application.Features.Bookings;

public sealed record BookingActionResult(bool IsSuccess, string? Error, string? ErrorCode = null);
