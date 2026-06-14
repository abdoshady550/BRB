namespace BRB.Contracts.Responses;

public sealed record BarberProfileResponse(
    Guid Id,
    Guid UserId,
    string ShopName,
    string? Bio,
    double? Latitude,
    double? Longitude,
    double? ServiceAreaKm,
    string VerificationStatus,
    double RatingAverage,
    int RatingCount,
    List<ServiceResponse> Services);

public sealed record BarberSearchItemResponse(
    Guid Id,
    string ShopName,
    double Latitude,
    double Longitude,
    double DistanceKm,
    double RatingAverage,
    int RatingCount,
    decimal MinPrice,
    bool IsAvailable);

public sealed record ServiceResponse(
    Guid Id,
    string Name,
    string Type,
    decimal Price,
    int DurationMinutes,
    bool IsActive);

public sealed record BarberVerificationResponse(
    Guid Id,
    Guid BarberId,
    string DocumentType,
    string Status,
    Guid? ReviewedBy,
    string? ReviewNotes);

public sealed record VerificationQueueItemResponse(
    Guid BarberId,
    string ShopName,
    string Status,
    DateTime RequestedAt);
