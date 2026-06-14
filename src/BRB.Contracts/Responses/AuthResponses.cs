namespace BRB.Contracts.Responses;

public sealed record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAt,
    UserResponse User);

public sealed record UserResponse(
    Guid Id,
    string FullName,
    string PhoneNumber,
    string Role,
    bool IsPhoneVerified,
    string? Email,
    string? ProfileImageUrl);

public sealed record OtpResponse(
    string Message,
    DateTime ExpiresAt);
