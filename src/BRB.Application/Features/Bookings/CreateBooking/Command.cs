namespace BRB.Application.Features.Bookings.CreateBooking;

public sealed record CreateBookingCommand(
    Guid CustomerId,
    Guid BarberId,
    Guid ServiceId,
    DateTime ScheduledAt,
    string? Street,
    string? City,
    string? Building,
    string? Apartment,
    string? Area,
    string? Governorate,
    string? Landmark,
    string? IdempotencyKey) : ICommand<CreateBookingResult>;

public sealed record CreateBookingResult(
    bool IsSuccess,
    Guid? BookingId,
    string? Error,
    string? ErrorCode = null);
