using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using BRB.Domain.Events;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.Booking;

public sealed class Booking : AggregateRoot
{
    public Guid CustomerId { get; private set; }
    public Guid BarberId { get; private set; }
    public Guid ServiceId { get; private set; }
    public Barber.BarberProfile? BarberProfile { get; private set; }
    public Barber.Service? Service { get; private set; }
    public BookingType Type { get; private set; }
    public DateTime ScheduledAt { get; private set; }
    public BookingStatus Status { get; private set; }
    public decimal Price { get; private set; }
    public decimal CommissionAmount { get; private set; }
    public Address? HomeServiceAddress { get; private set; }
    public Guid? PaymentId { get; private set; }
    public string? CancellationReason { get; private set; }

    private Booking() { }

    public Booking(
        Guid customerId,
        Guid barberId,
        Guid serviceId,
        BookingType type,
        DateTime scheduledAt,
        decimal price,
        decimal commissionAmount,
        Address? homeServiceAddress = null)
    {
        Guard.AgainstNegativeOrZero(price, nameof(price));
        Guard.AgainstNegative(commissionAmount, nameof(commissionAmount));

        if (type == BookingType.HomeVisit && homeServiceAddress is null)
            throw new ArgumentException("Home service bookings require an address.");

        CustomerId = customerId;
        BarberId = barberId;
        ServiceId = serviceId;
        Type = type;
        ScheduledAt = scheduledAt;
        Price = price;
        CommissionAmount = commissionAmount;
        HomeServiceAddress = homeServiceAddress;
        Status = BookingStatus.Pending;

        RaiseDomainEvent(new BookingCreatedDomainEvent(
            Id, customerId, barberId, serviceId, type, scheduledAt, price, commissionAmount));
    }

    public void Confirm()
    {
        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException($"Cannot confirm booking in {Status} status.");

        Status = BookingStatus.Confirmed;
        RaiseDomainEvent(new BookingConfirmedDomainEvent(Id, BarberId));
        MarkUpdated();
    }

    public void Start()
    {
        if (Status != BookingStatus.Confirmed)
            throw new InvalidOperationException($"Cannot start booking in {Status} status.");

        Status = BookingStatus.InProgress;
        MarkUpdated();
    }

    public void Complete()
    {
        if (Status != BookingStatus.InProgress)
            throw new InvalidOperationException($"Cannot complete booking in {Status} status.");

        Status = BookingStatus.Completed;
        RaiseDomainEvent(new BookingCompletedDomainEvent(
            Id, BarberId, CustomerId, Type == BookingType.InShop, CommissionAmount));
        MarkUpdated();
    }

    public void Cancel(string? reason = null)
    {
        if (Status is BookingStatus.Completed or BookingStatus.Cancelled)
            throw new InvalidOperationException($"Cannot cancel booking in {Status} status.");

        Status = BookingStatus.Cancelled;
        CancellationReason = reason;
        RaiseDomainEvent(new BookingCancelledDomainEvent(Id, BarberId, CustomerId));
        MarkUpdated();
    }

    public void Reject(string? reason = null)
    {
        if (Status != BookingStatus.Pending)
            throw new InvalidOperationException($"Cannot reject booking in {Status} status.");

        Status = BookingStatus.Rejected;
        CancellationReason = reason;
        MarkUpdated();
    }

    public void MarkNoShow()
    {
        if (Status is BookingStatus.Completed or BookingStatus.Cancelled)
            throw new InvalidOperationException($"Cannot mark no-show for booking in {Status} status.");

        Status = BookingStatus.NoShow;
        MarkUpdated();
    }

    public void AssignPayment(Guid paymentId)
    {
        PaymentId = paymentId;
        MarkUpdated();
    }
}
