using BRB.Application.Common.Interfaces;
using BRB.Domain.Events;

namespace BRB.Application.Features.Bookings.CreateBooking;

public sealed class BookingCreatedEventHandler : IEventHandler<BookingCreatedDomainEvent>
{
    private readonly INotificationService _notifications;
    private readonly ILogger<BookingCreatedEventHandler> _logger;

    public BookingCreatedEventHandler(
        INotificationService notifications,
        ILogger<BookingCreatedEventHandler> logger)
    {
        _notifications = notifications;
        _logger = logger;
    }

    public async Task Handle(BookingCreatedDomainEvent domainEvent, CancellationToken ct)
    {
        _logger.LogInformation(
            "Handling BookingCreated event: Booking={BookingId}, Barber={BarberId}",
            domainEvent.BookingId, domainEvent.BarberId);

        await _notifications.SendPushAsync(
            domainEvent.BarberId,
            "New Booking Request",
            $"You have a new booking request for {domainEvent.ScheduledAt:HH:mm}.",
            new Dictionary<string, string>
            {
                ["bookingId"] = domainEvent.BookingId.ToString(),
                ["type"] = "booking_request"
            });
    }
}
