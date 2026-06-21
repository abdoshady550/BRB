using BRB.Domain.Aggregates.Barber;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BRB.Infrastructure.Persistence.Configurations;

public sealed class BarberProfileConfiguration : IEntityTypeConfiguration<BarberProfile>
{
    public void Configure(EntityTypeBuilder<BarberProfile> builder)
    {
        builder.ToTable("BarberProfiles");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.ShopName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(b => b.Bio)
            .HasMaxLength(1000);

        builder.Property(b => b.VerificationStatus)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(b => b.RatingAverage)
            .HasPrecision(3, 2)
            .HasDefaultValue(0);

        builder.OwnsOne(b => b.Location, location =>
        {
            location.Property(l => l.Latitude).HasColumnName("Latitude").HasColumnType("float");
            location.Property(l => l.Longitude).HasColumnName("Longitude").HasColumnType("float");
        });

        builder.HasMany(b => b.Services)
            .WithOne()
            .HasForeignKey(s => s.BarberProfileId);

        builder.HasMany(b => b.VerificationDocuments)
            .WithOne()
            .HasForeignKey(v => v.BarberProfileId);

        builder.HasMany(b => b.AvailabilitySlots)
            .WithOne()
            .HasForeignKey(a => a.BarberProfileId);

        builder.HasIndex(b => b.UserId).IsUnique();
        builder.HasIndex(b => b.VerificationStatus);
    }
}

public sealed class ServiceConfiguration : IEntityTypeConfiguration<Service>
{
    public void Configure(EntityTypeBuilder<Service> builder)
    {
        builder.ToTable("Services");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(s => s.Type)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(s => s.Price)
            .HasPrecision(18, 2);

        builder.Property(s => s.DurationMinutes)
            .IsRequired();

        builder.HasIndex(s => s.BarberProfileId);
    }
}

public sealed class AvailabilitySlotConfiguration : IEntityTypeConfiguration<AvailabilitySlot>
{
    public void Configure(EntityTypeBuilder<AvailabilitySlot> builder)
    {
        builder.ToTable("AvailabilitySlots");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.DayOfWeek)
            .HasConversion<int>();

        builder.Property(a => a.StartTime)
            .HasConversion<TimeSpan>();

        builder.Property(a => a.EndTime)
            .HasConversion<TimeSpan>();

        builder.HasIndex(a => new { a.BarberProfileId, a.DayOfWeek });
    }
}

public sealed class BarberVerificationConfiguration : IEntityTypeConfiguration<BarberVerification>
{
    public void Configure(EntityTypeBuilder<BarberVerification> builder)
    {
        builder.ToTable("BarberVerifications");

        builder.HasKey(v => v.Id);

        builder.Property(v => v.DocumentType)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(v => v.DocumentUrl)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(v => v.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(v => v.ReviewNotes)
            .HasMaxLength(500);
    }
}
