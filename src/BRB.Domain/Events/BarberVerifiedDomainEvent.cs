using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record BarberVerifiedDomainEvent(
    Guid BarberId,
    Guid UserId) : DomainEvent;
