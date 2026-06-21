using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Wallet.GetBalance;

public sealed class GetWalletBalanceHandler : IQueryHandler<GetWalletBalanceQuery, WalletResponse?>
{
    private readonly IApplicationDbContext _context;

    public GetWalletBalanceHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WalletResponse?> Handle(GetWalletBalanceQuery query, CancellationToken ct)
    {
        var wallet = await _context.Wallets
            .Where(w => w.BarberProfileId == query.BarberId)
            .Select(w => new WalletResponse(
                w.Id,
                w.BarberProfileId,
                w.Balance.Amount,
                "EGP"))
            .FirstOrDefaultAsync(ct);

        return wallet;
    }
}
