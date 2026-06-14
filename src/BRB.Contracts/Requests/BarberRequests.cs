namespace BRB.Contracts.Requests;

public sealed record CreateBarberProfileRequest(
    string ShopName,
    string? Bio,
    double? Latitude,
    double? Longitude,
    double? ServiceAreaKm);

public sealed record UpdateBarberProfileRequest(
    string ShopName,
    string? Bio,
    double? Latitude,
    double? Longitude,
    double? ServiceAreaKm);

public sealed record VerifyBarberRequest(
    Guid BarberId,
    bool Approved,
    string? Notes);

public sealed record SearchBarbersRequest(
    double Latitude,
    double Longitude,
    double RadiusKm,
    string? ServiceName,
    int? MinRating,
    decimal? MaxPrice,
    int Page = 1,
    int PageSize = 20);
