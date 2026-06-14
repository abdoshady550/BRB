namespace BRB.Contracts.Responses;

public sealed record AvailabilitySlotResponse(
    Guid Id,
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime);

public sealed record TimeSlotResponse(
    DateTime Start,
    DateTime End,
    bool IsAvailable);
