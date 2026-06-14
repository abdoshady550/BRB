namespace BRB.Application.Features.Auth.Register;

public sealed record RegisterCommand(
    string FullName,
    string PhoneNumber,
    string Role) : ICommand<AuthResult>;

public sealed record AuthResult(
    bool IsSuccess,
    string? AccessToken,
    string? RefreshToken,
    DateTime? ExpiresAt,
    Guid? UserId,
    string? Error);
