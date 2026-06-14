namespace BRB.Contracts.Requests;

public sealed record RegisterRequest(
    string FullName,
    string PhoneNumber,
    string Role);

public sealed record LoginRequest(
    string PhoneNumber);

public sealed record VerifyOtpRequest(
    string PhoneNumber,
    string OtpCode);

public sealed record RefreshTokenRequest(
    string AccessToken,
    string RefreshToken);

public sealed record UpdateProfileRequest(
    string FullName,
    string? Email);
