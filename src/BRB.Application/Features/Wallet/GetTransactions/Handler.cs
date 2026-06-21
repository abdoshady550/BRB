using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Wallet.GetTransactions;

public sealed class GetWalletTransactionsHandler : IQueryHandler<GetWalletTransactionsQuery, List<WalletTransactionResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetWalletTransactionsHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WalletTransactionResponse>> Handle(GetWalletTransactionsQuery query, CancellationToken ct)
    {
        var wallet = await _context.Wallets
            .FirstOrDefaultAsync(w => w.BarberProfileId == query.BarberId, ct);

        if (wallet is null)
            return [];

        var transactions = await _context.WalletTransactions
            .Where(t => t.WalletId == wallet.Id)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(t => new WalletTransactionResponse(
                t.Id,
                t.Type.ToString(),
                t.Amount,
                t.BalanceAfter,
                t.ReferenceId,
                t.CreatedAtUtc))
            .ToListAsync(ct);

        return transactions;
    }
}
