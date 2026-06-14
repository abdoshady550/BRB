using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record BookingConfirmedDomainEvent(
    Guid BookingId,
    Guid BarberId) : DomainEvent;
