using BRB.Application.Common.Interfaces;
using BRB.Contracts.Responses;
using Mapster;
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
            .ProjectToType<WalletResponse>()
            .FirstOrDefaultAsync(w => w.BarberProfileId == query.BarberId, ct);

        return wallet;
    }
}
