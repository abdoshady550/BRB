using BRB.Application.Common.Interfaces;
using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Common.Enums;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Features.Bookings.CreateBooking;

public sealed class CreateBookingValidator : AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidator(IApplicationDbContext context)
    {
        RuleFor(x => x.CustomerId).NotEmpty();

        RuleFor(x => x.BarberId)
            .NotEmpty()
            .MustAsync(async (command, barberId, ct) =>
            {
                var barber = await context.BarberProfiles
                    .FirstOrDefaultAsync(b => b.Id == barberId, ct);
                return barber is not null && barber.VerificationStatus == VerificationStatus.Approved;
            })
            .WithMessage("Barber not found or not verified.");

        RuleFor(x => x.ServiceId)
            .NotEmpty()
            .MustAsync(async (command, serviceId, ct) =>
            {
                return await context.Services
                    .AnyAsync(s => s.Id == serviceId && s.BarberProfileId == command.BarberId && s.IsActive, ct);
            })
            .WithMessage("Service not found or does not belong to this barber.");

        RuleFor(x => x.ScheduledAt)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow.AddHours(1))
            .WithMessage("Booking must be at least 1 hour in the future.");

        When(x => x.City is not null, () =>
        {
            RuleFor(x => x.Street).NotEmpty().WithMessage("Street is required for home service address.");
            RuleFor(x => x.City).NotEmpty().WithMessage("City is required for home service address.");
        });
    }
}
