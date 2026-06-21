using BRB.Api.Filters;
using BRB.Application.Features.Auth.Login;
using BRB.Application.Features.Auth.RefreshToken;
using BRB.Application.Features.Auth.Register;
using BRB.Application.Features.Auth.VerifyOtp;
using BRB.Contracts.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BRB.Api.Controllers;

public sealed class AuthController : BaseController
{
    private readonly IMessageBus _bus;

    public AuthController(IMessageBus bus)
    {
        _bus = bus;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        var command = new RegisterCommand(request.FullName, request.PhoneNumber, request.Role);
        var result = await _bus.InvokeAsync<AuthResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, statusCode: result.Error switch
            {
                string e when e.Contains("already registered") => 409,
                _ => 400,
            });

        return Created(new { message = "Registration successful. Please verify your phone with OTP.", userId = result.UserId });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var command = new LoginCommand(request.PhoneNumber);
        var result = await _bus.InvokeAsync<LoginResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, statusCode: result.Error switch
            {
                string e when e.Contains("not registered") => 404,
                string e when e.Contains("deactivated") => 403,
                _ => 400,
            });

        return Ok(new { message = result.OtpMessage, expiresAt = result.ExpiresAt });
    }

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken ct)
    {
        var command = new VerifyOtpCommand(request.PhoneNumber, request.OtpCode);
        var result = await _bus.InvokeAsync<VerifyOtpResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, statusCode: 401);

        return Ok(new
        {
            accessToken = result.AccessToken,
            refreshToken = result.RefreshToken,
            expiresAt = result.ExpiresAt,
            userId = result.UserId,
            role = result.Role,
        });
    }

    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken ct)
    {
        var command = new RefreshTokenCommand(request.AccessToken, request.RefreshToken);
        var result = await _bus.InvokeAsync<RefreshTokenResult>(command, ct);

        if (!result.IsSuccess)
            return Fail(result.Error!, statusCode: 401);

        return Ok(new
        {
            accessToken = result.NewAccessToken,
            refreshToken = result.NewRefreshToken,
            expiresAt = result.ExpiresAt,
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public IActionResult Logout()
    {
        return Ok(new { message = "Logged out successfully." });
    }
}
