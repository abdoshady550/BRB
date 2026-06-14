namespace BRB.Application.Features.Auth.Login;

public sealed record LoginCommand(string PhoneNumber) : ICommand<LoginResult>;

public sealed record LoginResult(bool IsSuccess, string? OtpMessage, DateTime? ExpiresAt, string? Error);
