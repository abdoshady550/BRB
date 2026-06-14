using BRB.Application.Common.Interfaces;

namespace BRB.Infrastructure.Services;

public sealed class CommissionService : ICommissionService
{
    private readonly IConfigurationService _config;

    public CommissionService(IConfigurationService config)
    {
        _config = config;
    }

    public async Task<decimal> CalculateCommissionAsync(Guid barberId, decimal price, CancellationToken ct = default)
    {
        var rate = await _config.GetCommissionRateAsync("default", ct);
        return price * (rate / 100m);
    }
}
