namespace BRB.Contracts.Responses;

public sealed record BookingResponse(
    Guid Id,
    Guid CustomerId,
    Guid BarberId,
    string BarberShopName,
    Guid ServiceId,
    string ServiceName,
    string Type,
    DateTime ScheduledAt,
    string Status,
    decimal Price,
    decimal CommissionAmount,
    string? CancellationReason,
    DateTime CreatedAt);

public sealed record BookingListResponse(
    List<BookingResponse> Items,
    int TotalCount,
    int Page,
    int PageSize);
