using BRB.Contracts.Responses;

namespace BRB.Application.Features.Wallet.GetBalance;

public sealed record GetWalletBalanceQuery(Guid BarberId) : IQuery<WalletResponse?>;
