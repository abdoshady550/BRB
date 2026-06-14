using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using BRB.Domain.Events;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Wallet;

public sealed class Wallet : AggregateRoot
{
    public Guid BarberProfileId { get; private set; }
    public Money Balance { get; private set; }
    public string Currency => "EGP";

    private readonly List<WalletTransaction> _transactions = [];
    public IReadOnlyCollection<WalletTransaction> Transactions => _transactions.AsReadOnly();

    private Wallet() { }

    public Wallet(Guid barberProfileId)
    {
        BarberProfileId = barberProfileId;
        Balance = Money.EGP(0);
    }

    public WalletTransaction Credit(decimal amount, TransactionType type, Guid referenceId)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        var credit = Money.EGP(amount);
        Balance += credit;

        var transaction = new WalletTransaction(Id, type, amount, Balance.Amount, referenceId);
        _transactions.Add(transaction);

        RaiseDomainEvent(new WalletCreditedDomainEvent(
            Id, BarberProfileId, amount, Balance.Amount, type, referenceId));
        MarkUpdated();
        return transaction;
    }

    public WalletTransaction Debit(decimal amount, TransactionType type, Guid referenceId)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        var debit = Money.EGP(amount);

        if (Balance < debit)
            throw new InvalidOperationException(
                $"Insufficient wallet balance. Required: {debit}, Available: {Balance}");

        Balance -= debit;

        var transaction = new WalletTransaction(Id, type, -amount, Balance.Amount, referenceId);
        _transactions.Add(transaction);

        RaiseDomainEvent(new WalletDebitedDomainEvent(
            Id, BarberProfileId, amount, Balance.Amount, type, referenceId));
        MarkUpdated();
        return transaction;
    }

    public bool HasSufficientBalance(decimal amount)
    {
        return Balance >= Money.EGP(amount);
    }
}

public sealed class WalletTransaction : BaseEntity
{
    public Guid WalletId { get; private set; }
    public TransactionType Type { get; private set; }
    public decimal Amount { get; private set; }
    public decimal BalanceAfter { get; private set; }
    public Guid ReferenceId { get; private set; }

    private WalletTransaction() { }

    public WalletTransaction(Guid walletId, TransactionType type, decimal amount, decimal balanceAfter, Guid referenceId)
    {
        WalletId = walletId;
        Type = type;
        Amount = amount;
        BalanceAfter = balanceAfter;
        ReferenceId = referenceId;
    }
}
