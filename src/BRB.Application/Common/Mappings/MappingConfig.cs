using BRB.Contracts.Responses;
using BRB.Domain.Aggregates.Booking;
using BRB.Domain.Aggregates.Wallet;
using Mapster;

namespace BRB.Application.Common.Mappings;

public static class MappingConfig
{
    public static void Configure()
    {
        TypeAdapterConfig<Booking, BookingResponse>.NewConfig()
            .Map(dest => dest.Type, src => src.Type.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString());

        TypeAdapterConfig<Wallet, WalletResponse>.NewConfig()
            .Map(dest => dest.Balance, src => src.Balance.Amount)
            .Map(dest => dest.Currency, src => src.Balance.Currency);

        TypeAdapterConfig<WalletTransaction, WalletTransactionResponse>.NewConfig()
            .Map(dest => dest.Type, src => src.Type.ToString());

        TypeAdapterConfig<Domain.Aggregates.Barber.BarberProfile, BarberProfileResponse>.NewConfig()
            .Map(dest => dest.Latitude, src => src.Location != null ? src.Location.Latitude : (double?)null)
            .Map(dest => dest.Longitude, src => src.Location != null ? src.Location.Longitude : (double?)null)
            .Map(dest => dest.VerificationStatus, src => src.VerificationStatus.ToString())
            .Map(dest => dest.Services, src => src.Services
                .Where(s => s.IsActive)
                .Adapt<List<ServiceResponse>>());

        TypeAdapterConfig<Domain.Aggregates.Barber.Service, ServiceResponse>.NewConfig()
            .Map(dest => dest.Type, src => src.Type.ToString());

        TypeAdapterConfig<Domain.Aggregates.Payment.Payment, PaymentResponse>.NewConfig()
            .Map(dest => dest.Type, src => src.Type.ToString())
            .Map(dest => dest.Status, src => src.Status.ToString());

        TypeAdapterConfig<Domain.Aggregates.Review.Review, ReviewResponse>.NewConfig()
            .Map(dest => dest.CustomerName, src => "");

        TypeAdapterConfig<Infrastructure.Identity.ApplicationUser, UserResponse>.NewConfig();
    }
}
