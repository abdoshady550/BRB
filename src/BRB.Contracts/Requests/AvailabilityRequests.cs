namespace BRB.Contracts.Requests;

public sealed record SetAvailabilityRequest(
    List<AvailabilityDayRequest> Days);

public sealed record AvailabilityDayRequest(
    DayOfWeek DayOfWeek,
    TimeSpan StartTime,
    TimeSpan EndTime);

public sealed record GetSlotsRequest(
    Guid BarberId,
    DateTime Date);
