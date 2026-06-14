using BRB.Domain.Aggregates.Review;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BRB.Infrastructure.Persistence.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Rating)
            .IsRequired();

        builder.Property(r => r.Comment)
            .HasMaxLength(1000);

        builder.HasIndex(r => r.BookingId).IsUnique();
        builder.HasIndex(r => r.BarberId);
        builder.HasIndex(r => r.CustomerId);

        builder.Property(r => r.CreatedAtUtc).HasColumnName("CreatedAt");
    }
}
