using BRB.Domain.Aggregates.Wallet;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BRB.Infrastructure.Persistence.Configurations;

public sealed class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");

        builder.HasKey(w => w.Id);

        builder.Property(w => w.Balance)
            .HasConversion(
                m => m.Amount,
                a => Domain.Common.ValueObjects.Money.EGP(a))
            .HasPrecision(18, 2);

        builder.HasMany(w => w.Transactions)
            .WithOne()
            .HasForeignKey(t => t.WalletId);

        builder.HasIndex(w => w.BarberProfileId).IsUnique();

        builder.Property(w => w.CreatedAtUtc).HasColumnName("CreatedAt");
        builder.Property(w => w.UpdatedAtUtc).HasColumnName("UpdatedAt");
    }
}

public sealed class WalletTransactionConfiguration : IEntityTypeConfiguration<WalletTransaction>
{
    public void Configure(EntityTypeBuilder<WalletTransaction> builder)
    {
        builder.ToTable("WalletTransactions");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Type)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(t => t.Amount)
            .HasPrecision(18, 2);

        builder.Property(t => t.BalanceAfter)
            .HasPrecision(18, 2);

        builder.HasIndex(t => t.WalletId);
        builder.HasIndex(t => t.ReferenceId);
        builder.HasIndex(t => new { t.WalletId, t.ReferenceId });

        builder.Property(t => t.CreatedAtUtc).HasColumnName("CreatedAt");
    }
}
