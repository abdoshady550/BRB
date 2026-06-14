using BRB.Domain.Common.Enums;
using BRB.Domain.Events;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Payment;

public sealed class Payment : AggregateRoot
{
    public Guid BookingId { get; private set; }
    public Guid? PayerId { get; private set; } // Customer or Barber
    public string PaymentMethod { get; private set; }
    public PaymentType Type { get; private set; }
    public decimal Amount { get; private set; }
    public string Currency { get; private set; }
    public PaymentStatus Status { get; private set; }
    public string? GatewayReference { get; private set; }
    public string? GatewayResponse { get; private set; }
    public DateTime? CompletedAt { get; private set; }

    private Payment() { }

    public Payment(Guid bookingId, decimal amount, PaymentType type, string paymentMethod)
    {
        Guard.AgainstNegativeOrZero(amount, nameof(amount));
        BookingId = bookingId;
        Amount = amount;
        Currency = "EGP";
        Type = type;
        PaymentMethod = paymentMethod;
        Status = PaymentStatus.Pending;
    }

    public void Succeed(string gatewayReference, string? gatewayResponse = null)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Cannot succeed payment in {Status} status.");

        Status = PaymentStatus.Succeeded;
        GatewayReference = gatewayReference;
        GatewayResponse = gatewayResponse;
        CompletedAt = DateTime.UtcNow;

        RaiseDomainEvent(new PaymentSucceededDomainEvent(Id, BookingId, Amount));
        MarkUpdated();
    }

    public void Fail(string? gatewayResponse = null)
    {
        if (Status != PaymentStatus.Pending)
            throw new InvalidOperationException($"Cannot fail payment in {Status} status.");

        Status = PaymentStatus.Failed;
        GatewayResponse = gatewayResponse;
        MarkUpdated();
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Succeeded)
            throw new InvalidOperationException("Can only refund a succeeded payment.");

        Status = PaymentStatus.Refunded;
        MarkUpdated();
    }
}
