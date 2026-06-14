using BRB.Application.Common.Interfaces;

namespace BRB.Infrastructure.Services;

public sealed class ConfigurationService : IConfigurationService
{
    private readonly Dictionary<string, decimal> _commissionRates = new()
    {
        ["platform"] = 20m,
        ["direct"] = 5m,
        ["default"] = 20m,
    };

    public Task<decimal> GetCommissionRateAsync(string acquisitionSource, CancellationToken ct = default)
    {
        var rate = _commissionRates.GetValueOrDefault(acquisitionSource, _commissionRates["default"]);
        return Task.FromResult(rate);
    }

    public Task<decimal> GetCancellationRefundPercentageAsync(int hoursBeforeBooking, CancellationToken ct = default)
    {
        var percentage = hoursBeforeBooking switch
        {
            > 24 => 100m,
            > 2 => 50m,
            _ => 0m
        };
        return Task.FromResult(percentage);
    }
}
