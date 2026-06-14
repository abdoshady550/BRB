using BRB.Application.Common.Interfaces;

namespace BRB.Application.Features.Auth.Login;

public sealed class LoginHandler : ICommandHandler<LoginCommand, LoginResult>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;
    private readonly ILogger<LoginHandler> _logger;

    public LoginHandler(
        IIdentityService identityService,
        IJwtService jwtService,
        ILogger<LoginHandler> logger)
    {
        _identityService = identityService;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<LoginResult> Handle(LoginCommand command, CancellationToken ct)
    {
        if (!await _identityService.UserExistsAsync(command.PhoneNumber))
            return new LoginResult(false, null, null, "Phone number not registered.");

        if (!await _identityService.IsUserActiveAsync(command.PhoneNumber))
            return new LoginResult(false, null, null, "Account is deactivated.");

        await _jwtService.GenerateOtpCodeAsync(command.PhoneNumber);

        _logger.LogInformation("OTP sent to {Phone}", command.PhoneNumber);

        return new LoginResult(true, "OTP sent successfully.", DateTime.UtcNow.AddMinutes(5), null);
    }
}
