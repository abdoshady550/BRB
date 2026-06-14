using BRB.Application.Common.Interfaces;
using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Aggregates.User;
using BRB.Domain.Aggregates.Wallet;
using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;

namespace BRB.Application.Features.Auth.Register;

public sealed class RegisterHandler : ICommandHandler<RegisterCommand, AuthResult>
{
    private readonly IApplicationDbContext _context;
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;
    private readonly ILogger<RegisterHandler> _logger;
    private static readonly Dictionary<string, UserRole> RoleMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["customer"] = UserRole.Customer,
        ["barber"] = UserRole.Barber,
        ["admin"] = UserRole.Admin,
    };

    public RegisterHandler(
        IApplicationDbContext context,
        IIdentityService identityService,
        IJwtService jwtService,
        ILogger<RegisterHandler> logger)
    {
        _context = context;
        _identityService = identityService;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<AuthResult> Handle(RegisterCommand command, CancellationToken ct)
    {
        var userExists = await _identityService.UserExistsAsync(command.PhoneNumber);
        if (userExists)
            return new AuthResult(false, null, null, null, null, "Phone number already registered.");

        if (!RoleMap.TryGetValue(command.Role, out var role))
            return new AuthResult(false, null, null, null, null, "Invalid role. Must be customer, barber, or admin.");

        var phoneNumber = PhoneNumber.Egypt(command.PhoneNumber);

        var user = new Domain.Aggregates.User.User(command.FullName, phoneNumber, role);
        _context.Users.Add(user);

        var (success, error, identityUserId) = await _identityService.CreateUserAsync(command.PhoneNumber, command.FullName, command.Role);
        if (!success)
            return new AuthResult(false, null, null, null, null, error);

        if (role == UserRole.Barber)
        {
            var barberProfile = new BarberProfile(user.Id, command.FullName);
            _context.BarberProfiles.Add(barberProfile);

            var wallet = new global::BRB.Domain.Aggregates.Wallet.Wallet(barberProfile.Id);
            _context.Wallets.Add(wallet);
        }

        await _context.SaveChangesAsync(ct);

        _logger.LogInformation("User registered: {Phone} as {Role}", command.PhoneNumber, command.Role);

        await _jwtService.GenerateOtpCodeAsync(command.PhoneNumber);

        return new AuthResult(true, null, null, null, user.Id, null);
    }
}
