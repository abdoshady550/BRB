using BRB.Domain.Aggregates.Booking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BRB.Infrastructure.Persistence.Configurations;

public sealed class BookingConfiguration : IEntityTypeConfiguration<Booking>
{
    public void Configure(EntityTypeBuilder<Booking> builder)
    {
        builder.ToTable("Bookings");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(b => b.Type)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(b => b.Price)
            .HasPrecision(18, 2);

        builder.Property(b => b.CommissionAmount)
            .HasPrecision(18, 2);

        builder.Property(b => b.CancellationReason)
            .HasMaxLength(500);

        builder.OwnsOne(b => b.HomeServiceAddress, address =>
        {
            address.Property(a => a.Street).HasColumnName("Street").HasMaxLength(200);
            address.Property(a => a.City).HasColumnName("City").HasMaxLength(100);
            address.Property(a => a.Building).HasColumnName("Building").HasMaxLength(50);
            address.Property(a => a.Apartment).HasColumnName("Apartment").HasMaxLength(50);
            address.Property(a => a.Area).HasColumnName("Area").HasMaxLength(100);
            address.Property(a => a.Governorate).HasColumnName("Governorate").HasMaxLength(100);
            address.Property(a => a.Landmark).HasColumnName("Landmark").HasMaxLength(200);
        });

        builder.HasIndex(b => b.BarberId);
        builder.HasIndex(b => b.CustomerId);
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => new { b.BarberId, b.ScheduledAt });

        builder.HasOne(b => b.BarberProfile)
            .WithMany()
            .HasForeignKey(b => b.BarberId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne(b => b.Service)
            .WithMany()
            .HasForeignKey(b => b.ServiceId)
            .OnDelete(DeleteBehavior.NoAction);

        builder.Property(b => b.CreatedAtUtc)
            .HasColumnName("CreatedAt");
        builder.Property(b => b.UpdatedAtUtc)
            .HasColumnName("UpdatedAt");
    }
}
