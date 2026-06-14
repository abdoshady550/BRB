using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Mapster;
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
            .ProjectToType<WalletTransactionResponse>()
            .ToListAsync(ct);

        return transactions;
    }
}
