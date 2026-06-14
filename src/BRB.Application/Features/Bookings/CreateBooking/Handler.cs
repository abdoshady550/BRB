using BRB.Application.Common.Interfaces;
using BRB.Domain.Aggregates.Booking;
using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.CreateBooking;

public sealed class CreateBookingHandler : ICommandHandler<CreateBookingCommand, CreateBookingResult>
{
    private readonly IApplicationDbContext _context;
    private readonly ICommissionService _commissionService;
    private readonly ILogger<CreateBookingHandler> _logger;

    public CreateBookingHandler(
        IApplicationDbContext context,
        ICommissionService commissionService,
        ILogger<CreateBookingHandler> logger)
    {
        _context = context;
        _commissionService = commissionService;
        _logger = logger;
    }

    public async Task<CreateBookingResult> Handle(CreateBookingCommand command, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(command.IdempotencyKey))
        {
            var existingBooking = await _context.Bookings
                .FirstOrDefaultAsync(b =>
                    b.CustomerId == command.CustomerId &&
                    b.CreatedAtUtc > DateTime.UtcNow.AddHours(-1) &&
                    EF.Property<string>(b, "IdempotencyKey") == command.IdempotencyKey, ct);

            if (existingBooking is not null)
                return new CreateBookingResult(true, existingBooking.Id, null);
        }

        var service = await _context.Services
            .FirstOrDefaultAsync(s => s.Id == command.ServiceId && s.IsActive, ct);

        if (service is null)
            return new CreateBookingResult(false, null, "Service not found.", "SERVICE_NOT_FOUND");

        var slotEnd = command.ScheduledAt.AddMinutes(service.DurationMinutes);
        var hasConflict = await _context.Bookings
            .AnyAsync(b =>
                b.BarberId == command.BarberId &&
                b.Status != BookingStatus.Cancelled &&
                b.Status != BookingStatus.Rejected &&
                b.ScheduledAt < slotEnd &&
                b.ScheduledAt.AddMinutes(service.DurationMinutes) > command.ScheduledAt, ct);

        if (hasConflict)
            return new CreateBookingResult(false, null, "Time slot is already booked.", "SLOT_CONFLICT");

        var bookingType = service.Type == Domain.Common.Enums.ServiceType.HomeVisit
            ? BookingType.HomeVisit
            : BookingType.InShop;

        var commission = await _commissionService.CalculateCommissionAsync(command.BarberId, service.Price, ct);

        if (bookingType == BookingType.InShop)
        {
            var wallet = await _context.Wallets
                .FirstOrDefaultAsync(w => w.BarberProfileId == command.BarberId, ct);

            if (wallet is null || !wallet.HasSufficientBalance(commission))
                return new CreateBookingResult(false, null,
                    "Barber wallet has insufficient balance for commission. Please recharge.",
                    "INSUFFICIENT_WALLET");
        }

        Address? address = null;
        if (bookingType == BookingType.HomeVisit && command.City is not null)
        {
            address = new Address(
                command.Street!,
                command.City,
                command.Building,
                command.Apartment,
                command.Area,
                command.Governorate,
                command.Landmark);
        }

        var booking = new Booking(
            command.CustomerId,
            command.BarberId,
            command.ServiceId,
            bookingType,
            command.ScheduledAt,
            service.Price,
            commission,
            address);

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Booking {BookingId} created: Barber={BarberId}, Customer={CustomerId}, Type={Type}, Amount={Price}",
            booking.Id, command.BarberId, command.CustomerId, bookingType, service.Price);

        return new CreateBookingResult(true, booking.Id, null);
    }
}
