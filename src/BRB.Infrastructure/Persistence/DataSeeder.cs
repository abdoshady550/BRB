using BRB.Domain.Aggregates.Barber;
using BRB.Domain.Aggregates.Wallet;
using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using BRB.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using User = BRB.Domain.Aggregates.User.User;

namespace BRB.Infrastructure.Persistence;

public sealed class DataSeeder
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ILogger<DataSeeder> _logger;

    private static readonly string[] RoleNames = ["Customer", "Barber", "Admin"];

    public DataSeeder(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ILogger<DataSeeder> logger)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        _logger.LogInformation("Starting data seeding...");

        await SeedRolesAsync();
        await SeedUsersAsync();

        _logger.LogInformation("Data seeding completed.");
    }

    private async Task SeedRolesAsync()
    {
        foreach (var roleName in RoleNames)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                await _roleManager.CreateAsync(new ApplicationRole(roleName));
                _logger.LogInformation("Created role: {Role}", roleName);
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        await SeedAdminAsync();
        await SeedBarberAsync();
        await SeedCustomerAsync();
    }

    private async Task SeedAdminAsync()
    {
        if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == "01000000001"))
            return;

        var phoneNumber = PhoneNumber.Egypt("01000000001");
        var identityUser = new ApplicationUser
        {
            UserName = "01000000001",
            PhoneNumber = "01000000001",
            FullName = "Admin User",
            IsActive = true,
            PhoneNumberConfirmed = true,
        };

        var result = await _userManager.CreateAsync(identityUser, "Admin@123");
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create admin user: {Errors}", string.Join(", ", result.Errors));
            return;
        }

        await _userManager.AddToRoleAsync(identityUser, "Admin");

        var domainUser = new User("Admin User", phoneNumber, UserRole.Admin);
        _context.Users.Add(domainUser);
        identityUser.DomainUserId = domainUser.Id;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created admin user: 01000000001 / Admin@123");
    }

    private async Task SeedBarberAsync()
    {
        if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == "01000000002"))
            return;

        var phoneNumber = PhoneNumber.Egypt("01000000002");
        var identityUser = new ApplicationUser
        {
            UserName = "01000000002",
            PhoneNumber = "01000000002",
            FullName = "Ahmed the Barber",
            IsActive = true,
            PhoneNumberConfirmed = true,
        };

        var result = await _userManager.CreateAsync(identityUser, "Barber@123");
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create barber user: {Errors}", string.Join(", ", result.Errors));
            return;
        }

        await _userManager.AddToRoleAsync(identityUser, "Barber");

        var domainUser = new User("Ahmed the Barber", phoneNumber, UserRole.Barber);
        _context.Users.Add(domainUser);
        identityUser.DomainUserId = domainUser.Id;
        await _context.SaveChangesAsync();

        var barberProfile = new BarberProfile(domainUser.Id, "Ahmed's Barber Shop");
        barberProfile.UpdateDetails("Ahmed's Barber Shop",
            "Expert barber with 10 years of experience. Specializing in modern and classic cuts.",
            new Location(30.0444, 31.2357), 15.0);
        barberProfile.Approve(domainUser.Id);

        barberProfile.AddService("Haircut", ServiceType.InShop, 100, 30);
        barberProfile.AddService("Beard Trim", ServiceType.InShop, 50, 15);
        barberProfile.AddService("Full Grooming", ServiceType.InShop, 200, 60);
        barberProfile.AddService("Home Haircut", ServiceType.HomeVisit, 250, 45);

        barberProfile.SetAvailability(DayOfWeek.Saturday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));
        barberProfile.SetAvailability(DayOfWeek.Sunday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));
        barberProfile.SetAvailability(DayOfWeek.Monday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));
        barberProfile.SetAvailability(DayOfWeek.Tuesday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));
        barberProfile.SetAvailability(DayOfWeek.Wednesday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));
        barberProfile.SetAvailability(DayOfWeek.Thursday, new TimeSpan(9, 0, 0), new TimeSpan(21, 0, 0));

        _context.BarberProfiles.Add(barberProfile);
        await _context.SaveChangesAsync();

        var wallet = new Wallet(barberProfile.Id);
        wallet.Credit(5000, TransactionType.TopUp, Guid.NewGuid());
        _context.Wallets.Add(wallet);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created barber user: 01000000002 / Barber@123");
    }

    private async Task SeedCustomerAsync()
    {
        if (await _userManager.Users.AnyAsync(u => u.PhoneNumber == "01000000003"))
            return;

        var phoneNumber = PhoneNumber.Egypt("01000000003");
        var identityUser = new ApplicationUser
        {
            UserName = "01000000003",
            PhoneNumber = "01000000003",
            FullName = "Omar Customer",
            IsActive = true,
            PhoneNumberConfirmed = true,
        };

        var result = await _userManager.CreateAsync(identityUser, "Customer@123");
        if (!result.Succeeded)
        {
            _logger.LogWarning("Failed to create customer user: {Errors}", string.Join(", ", result.Errors));
            return;
        }

        await _userManager.AddToRoleAsync(identityUser, "Customer");

        var domainUser = new User("Omar Customer", phoneNumber, UserRole.Customer);
        _context.Users.Add(domainUser);
        identityUser.DomainUserId = domainUser.Id;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Created customer user: 01000000003 / Customer@123");
    }
}
