namespace BRB.Application.Features.Auth.RefreshToken;

public sealed record RefreshTokenCommand(
    string AccessToken,
    string RefreshToken) : ICommand<RefreshTokenResult>;

public sealed record RefreshTokenResult(
    bool IsSuccess,
    string? NewAccessToken,
    string? NewRefreshToken,
    DateTime? ExpiresAt,
    string? Error);
