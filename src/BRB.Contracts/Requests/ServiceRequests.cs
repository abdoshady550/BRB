namespace BRB.Contracts.Requests;

public sealed record CreateServiceRequest(
    string Name,
    string Type,
    decimal Price,
    int DurationMinutes);

public sealed record UpdateServiceRequest(
    string Name,
    decimal Price,
    int DurationMinutes);
