using BRB.Domain.Common.Enums;
using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record WalletCreditedDomainEvent(
    Guid WalletId,
    Guid BarberId,
    decimal Amount,
    decimal BalanceAfter,
    TransactionType TransactionType,
    Guid ReferenceId) : DomainEvent;
