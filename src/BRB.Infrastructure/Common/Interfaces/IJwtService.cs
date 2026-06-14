using BRB.Contracts.Responses;

namespace BRB.Application.Common.Interfaces;

public interface IJwtService
{
    Task<AuthResponse> GenerateAuthTokenAsync(Guid userId, string fullName, string phoneNumber, IList<string> roles);
    Task<AuthResponse> RefreshTokenAsync(string accessToken, string refreshToken);
    Task<string> GenerateOtpCodeAsync(string phoneNumber);
    Task<bool> ValidateOtpCodeAsync(string phoneNumber, string code);
}
