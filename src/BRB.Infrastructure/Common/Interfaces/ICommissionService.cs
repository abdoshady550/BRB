namespace BRB.Application.Common.Interfaces;

public interface ICommissionService
{
    Task<decimal> CalculateCommissionAsync(Guid barberId, decimal price, CancellationToken ct = default);
}
