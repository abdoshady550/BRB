using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace BRB.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;
}

public class JwtService : IJwtService
{
    private readonly JwtOptions _options;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ILogger<JwtService> _logger;
    private static readonly Dictionary<string, OtpEntry> _otpStore = new();

    public JwtService(
        IOptions<JwtOptions> options,
        UserManager<ApplicationUser> userManager,
        ILogger<JwtService> logger)
    {
        _options = options.Value;
        _userManager = userManager;
        _logger = logger;
    }

    public async Task<AuthResponse> GenerateAuthTokenAsync(Guid userId, string fullName, string phoneNumber, IList<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            throw new InvalidOperationException("User not found.");

        var accessToken = GenerateAccessToken(user, roles);
        var refreshToken = GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryAtUtc = DateTime.UtcNow.AddDays(_options.RefreshTokenExpirationDays);
        await _userManager.UpdateAsync(user);

        return new AuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddMinutes(_options.AccessTokenExpirationMinutes),
            new UserResponse(
                userId,
                fullName,
                phoneNumber,
                roles.FirstOrDefault() ?? string.Empty,
                user.IsPhoneVerified,
                user.Email,
                null));
    }

    public async Task<AuthResponse> RefreshTokenAsync(string accessToken, string refreshToken)
    {
        var principal = GetPrincipalFromExpiredToken(accessToken);
        var userId = Guid.Parse(principal.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null || user.RefreshToken != refreshToken || user.RefreshTokenExpiryAtUtc < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        var roles = await _userManager.GetRolesAsync(user);
        return await GenerateAuthTokenAsync(userId, user.FullName, user.PhoneNumber ?? string.Empty, roles);
    }

    public virtual Task<string> GenerateOtpCodeAsync(string phoneNumber)
    {
        var code = RandomNumberGenerator.GetInt32(100000, 999999).ToString();
        _otpStore[phoneNumber] = new OtpEntry(code, DateTime.UtcNow.AddMinutes(5));
        _logger.LogInformation("OTP for {Phone}: {Code}", phoneNumber, code);
        return Task.FromResult(code);
    }

    public virtual Task<bool> ValidateOtpCodeAsync(string phoneNumber, string code)
    {
        if (_otpStore.TryGetValue(phoneNumber, out var entry) && !entry.IsExpired && entry.Code == code)
        {
            _otpStore.Remove(phoneNumber);
            return Task.FromResult(true);
        }
        return Task.FromResult(false);
    }

    private string GenerateAccessToken(ApplicationUser user, IList<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.MobilePhone, user.PhoneNumber ?? string.Empty),
            new("isPhoneVerified", user.IsPhoneVerified.ToString().ToLower()),
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_options.AccessTokenExpirationMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string GenerateRefreshToken()
    {
        var randomBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Convert.ToBase64String(randomBytes);
    }

    private ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.SecretKey));

        var validation = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = false,
            ValidateIssuerSigningKey = true,
            ValidIssuer = _options.Issuer,
            ValidAudience = _options.Audience,
            IssuerSigningKey = key,
        };

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(token, validation, out var securityToken);

        if (securityToken is not JwtSecurityToken jwtToken ||
            !jwtToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
        {
            throw new SecurityTokenException("Invalid token.");
        }

        return principal;
    }

    private sealed record OtpEntry(string Code, DateTime ExpiresAt)
    {
        public bool IsExpired => DateTime.UtcNow > ExpiresAt;
    }
}
