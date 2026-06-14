namespace BRB.Application.Common.Interfaces;

public interface IConfigurationService
{
    Task<decimal> GetCommissionRateAsync(string acquisitionSource, CancellationToken ct = default);
    Task<decimal> GetCancellationRefundPercentageAsync(int hoursBeforeBooking, CancellationToken ct = default);
}
