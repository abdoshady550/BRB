using BRB.Domain.Aggregates.Payment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BRB.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<global::BRB.Domain.Aggregates.Payment.Payment>
{
    public void Configure(EntityTypeBuilder<global::BRB.Domain.Aggregates.Payment.Payment> builder)
    {
        builder.ToTable("Payments");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.PaymentMethod)
            .HasMaxLength(100);

        builder.Property(p => p.Type)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.Currency)
            .HasMaxLength(3)
            .IsFixedLength()
            .HasDefaultValue("EGP");

        builder.Property(p => p.GatewayReference)
            .HasMaxLength(200);

        builder.HasIndex(p => p.BookingId);
        builder.HasIndex(p => p.GatewayReference);

        builder.Property(p => p.CreatedAtUtc).HasColumnName("CreatedAt");
        builder.Property(p => p.UpdatedAtUtc).HasColumnName("UpdatedAt");
    }
}

public sealed class PayoutConfiguration : IEntityTypeConfiguration<Payout>
{
    public void Configure(EntityTypeBuilder<Payout> builder)
    {
        builder.ToTable("Payouts");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Amount)
            .HasPrecision(18, 2);

        builder.Property(p => p.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(p => p.GatewayReference)
            .HasMaxLength(200);

        builder.HasIndex(p => p.BarberId);
        builder.HasIndex(p => p.BookingId);

        builder.Property(p => p.CreatedAtUtc).HasColumnName("CreatedAt");
    }
}
