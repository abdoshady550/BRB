using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record PaymentSucceededDomainEvent(
    Guid PaymentId,
    Guid BookingId,
    decimal Amount) : DomainEvent;
