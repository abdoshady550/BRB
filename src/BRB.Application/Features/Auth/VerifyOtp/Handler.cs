using BRB.Application.Common.Interfaces;
using BRB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Auth.VerifyOtp;

public sealed class VerifyOtpHandler : ICommandHandler<VerifyOtpCommand, VerifyOtpResult>
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;
    private readonly IApplicationDbContext _context;
    private readonly ILogger<VerifyOtpHandler> _logger;

    public VerifyOtpHandler(
        UserManager<ApplicationUser> userManager,
        IIdentityService identityService,
        IJwtService jwtService,
        IApplicationDbContext context,
        ILogger<VerifyOtpHandler> logger)
    {
        _userManager = userManager;
        _identityService = identityService;
        _jwtService = jwtService;
        _context = context;
        _logger = logger;
    }

    public async Task<VerifyOtpResult> Handle(VerifyOtpCommand command, CancellationToken ct)
    {
        var isValid = await _jwtService.ValidateOtpCodeAsync(command.PhoneNumber, command.OtpCode);
        if (!isValid)
            return new VerifyOtpResult(false, null, null, null, null, null, "Invalid or expired OTP.");

        var user = await _userManager.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == command.PhoneNumber, ct);

        if (user is null)
            return new VerifyOtpResult(false, null, null, null, null, null, "User not found.");

        var domainUser = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == user.DomainUserId, ct);

        if (domainUser is not null && !domainUser.IsPhoneVerified)
        {
            domainUser.VerifyPhone();
            await _context.SaveChangesAsync(ct);
        }

        await _identityService.MarkPhoneAsConfirmedAsync(command.PhoneNumber);

        var roles = await _userManager.GetRolesAsync(user);
        var authResponse = await _jwtService.GenerateAuthTokenAsync(user.Id, user.FullName, command.PhoneNumber, roles);

        _logger.LogInformation("User {Phone} verified OTP successfully.", command.PhoneNumber);

        return new VerifyOtpResult(
            true,
            authResponse.AccessToken,
            authResponse.RefreshToken,
            authResponse.ExpiresAt,
            user.Id,
            roles.FirstOrDefault(),
            null);
    }
}
