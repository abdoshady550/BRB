using BRB.Application.Common.Interfaces;
using BRB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BRB.IntegrationTests.TestInfrastructure;

public sealed class TestJwtService : JwtService
{
    private static readonly Dictionary<string, string> _testOtps = new();

    public TestJwtService(
        IOptions<JwtOptions> options,
        UserManager<ApplicationUser> userManager,
        ILogger<JwtService> logger)
        : base(options, userManager, logger)
    {
    }

    public override Task<string> GenerateOtpCodeAsync(string phoneNumber)
    {
        var code = "999999";
        lock (_testOtps)
        {
            _testOtps[phoneNumber] = code;
        }
        return Task.FromResult(code);
    }

    public override Task<bool> ValidateOtpCodeAsync(string phoneNumber, string code)
    {
        lock (_testOtps)
        {
            if (_testOtps.TryGetValue(phoneNumber, out var expected) && expected == code)
            {
                _testOtps.Remove(phoneNumber);
                return Task.FromResult(true);
            }
        }
        return base.ValidateOtpCodeAsync(phoneNumber, code);
    }
}
