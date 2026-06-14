namespace BRB.Contracts.Requests;

public sealed record CreateBookingRequest(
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
    string? IdempotencyKey);

public sealed record CancelBookingRequest(
    string? Reason);

public sealed record RejectBookingRequest(
    string? Reason);
