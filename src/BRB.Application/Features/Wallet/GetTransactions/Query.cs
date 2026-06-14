using BRB.Contracts.Responses;

namespace BRB.Application.Features.Wallet.GetTransactions;

public sealed record GetWalletTransactionsQuery(
    Guid BarberId,
    int Page = 1,
    int PageSize = 20) : IQuery<List<WalletTransactionResponse>>;
