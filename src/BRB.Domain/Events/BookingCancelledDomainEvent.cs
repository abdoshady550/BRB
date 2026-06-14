using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record BookingCancelledDomainEvent(
    Guid BookingId,
    Guid BarberId,
    Guid CustomerId) : DomainEvent;
