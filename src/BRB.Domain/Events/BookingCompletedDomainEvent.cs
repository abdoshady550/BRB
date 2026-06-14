using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record BookingCompletedDomainEvent(
    Guid BookingId,
    Guid BarberId,
    Guid CustomerId,
    bool IsInShop,
    decimal CommissionAmount) : DomainEvent;
