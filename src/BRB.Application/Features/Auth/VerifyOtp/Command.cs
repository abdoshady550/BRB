namespace BRB.Application.Features.Auth.VerifyOtp;

public sealed record VerifyOtpCommand(
    string PhoneNumber,
    string OtpCode) : ICommand<VerifyOtpResult>;

public sealed record VerifyOtpResult(
    bool IsSuccess,
    string? AccessToken,
    string? RefreshToken,
    DateTime? ExpiresAt,
    Guid? UserId,
    string? Role,
    string? Error);
