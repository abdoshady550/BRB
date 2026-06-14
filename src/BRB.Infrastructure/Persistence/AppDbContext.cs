using System.Reflection;
using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Aggregates.Booking;
using BRB.Domain.Aggregates.Payment;
using BRB.Domain.Aggregates.Review;
using BRB.Domain.Aggregates.Wallet;
using BRB.Infrastructure.Identity;
using BRB.Infrastructure.Persistence.Interceptors;
using BRB.Application.Common.Interfaces;
using BRB.SharedKernel;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BRB.Infrastructure.Persistence;

public class AppDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>, IApplicationDbContext
{
    private readonly PublishDomainEventsInterceptor _domainEventsInterceptor;

    public AppDbContext(
        DbContextOptions<AppDbContext> options,
        PublishDomainEventsInterceptor domainEventsInterceptor)
        : base(options)
    {
        _domainEventsInterceptor = domainEventsInterceptor;
    }

    public new DbSet<Domain.Aggregates.User.User> Users => Set<Domain.Aggregates.User.User>();
    public DbSet<BarberProfile> BarberProfiles => Set<BarberProfile>();
    public DbSet<BarberVerification> BarberVerifications => Set<BarberVerification>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<AvailabilitySlot> AvailabilitySlots => Set<AvailabilitySlot>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Wallet> Wallets => Set<Wallet>();
    public DbSet<WalletTransaction> WalletTransactions => Set<WalletTransaction>();
    public DbSet<global::BRB.Domain.Aggregates.Payment.Payment> Payments => Set<global::BRB.Domain.Aggregates.Payment.Payment>();
    public DbSet<Payout> Payouts => Set<Payout>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
    public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Ignore<DomainEvent>();
        builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.AddInterceptors(_domainEventsInterceptor);
        base.OnConfiguring(optionsBuilder);
    }
}
