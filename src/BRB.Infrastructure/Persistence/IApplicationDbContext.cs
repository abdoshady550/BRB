using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Aggregates.Booking;
using BRB.Domain.Aggregates.Payment;
using BRB.Domain.Aggregates.Review;
using BRB.Domain.Aggregates.Wallet;
using BRB.SharedKernel;
using Microsoft.EntityFrameworkCore;

namespace BRB.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Domain.Aggregates.User.User> Users { get; }
    DbSet<BarberProfile> BarberProfiles { get; }
    DbSet<Service> Services { get; }
    DbSet<AvailabilitySlot> AvailabilitySlots { get; }
    DbSet<Booking> Bookings { get; }
    DbSet<Wallet> Wallets { get; }
    DbSet<WalletTransaction> WalletTransactions { get; }
    DbSet<global::BRB.Domain.Aggregates.Payment.Payment> Payments { get; }
    DbSet<Payout> Payouts { get; }
    DbSet<Review> Reviews { get; }
    DbSet<OutboxMessage> OutboxMessages { get; }
    DbSet<InboxMessage> InboxMessages { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
