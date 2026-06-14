using BRB.Application.Common.Interfaces;

namespace BRB.Application.Features.Auth.RefreshToken;

public sealed class RefreshTokenHandler : ICommandHandler<RefreshTokenCommand, RefreshTokenResult>
{
    private readonly IJwtService _jwtService;

    public RefreshTokenHandler(IJwtService jwtService)
    {
        _jwtService = jwtService;
    }

    public async Task<RefreshTokenResult> Handle(RefreshTokenCommand command, CancellationToken ct)
    {
        try
        {
            var authResponse = await _jwtService.RefreshTokenAsync(command.AccessToken, command.RefreshToken);
            return new RefreshTokenResult(
                true,
                authResponse.AccessToken,
                authResponse.RefreshToken,
                authResponse.ExpiresAt,
                null);
        }
        catch (UnauthorizedAccessException ex)
        {
            return new RefreshTokenResult(false, null, null, null, ex.Message);
        }
    }
}
