using BRB.Domain.Common.Enums;
using BRB.SharedKernel;

namespace BRB.Domain.Events;

public sealed record BookingCreatedDomainEvent(
    Guid BookingId,
    Guid CustomerId,
    Guid BarberId,
    Guid ServiceId,
    BookingType Type,
    DateTime ScheduledAt,
    decimal Price,
    decimal CommissionAmount) : DomainEvent;
