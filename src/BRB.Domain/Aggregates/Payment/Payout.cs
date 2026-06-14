using BRB.Domain.Common.Enums;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Payment;

public sealed class Payout : AggregateRoot
{
    public Guid BarberId { get; private set; }
    public Guid BookingId { get; private set; }
    public decimal Amount { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? GatewayReference { get; private set; }
    public DateTime? CompletedAtUtc { get; private set; }

    private Payout() { }

    public Payout(Guid barberId, Guid bookingId, decimal amount)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        BarberId = barberId;
        BookingId = bookingId;
        Amount = amount;
        Status = PaymentStatus.Pending;
    }

    public void MarkCompleted(string gatewayReference)
    {
        Status = PaymentStatus.Succeeded;
        GatewayReference = gatewayReference;
        CompletedAtUtc = DateTime.UtcNow;
        MarkUpdated();
    }

    public void MarkFailed()
    {
        Status = PaymentStatus.Failed;
        MarkUpdated();
    }
}
