using BRB.Application.Common.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace BRB.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(bool Success, string? Error, Guid? UserId)> CreateUserAsync(string phoneNumber, string fullName, string role)
    {
        var existingUser = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        if (existingUser is not null)
            return (false, "Phone number already registered.", null);

        var identityUser = new ApplicationUser
        {
            UserName = phoneNumber,
            PhoneNumber = phoneNumber,
            FullName = fullName,
            IsActive = true,
        };

        var result = await _userManager.CreateAsync(identityUser);
        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)), null);

        await _userManager.AddToRoleAsync(identityUser, role);
        return (true, null, identityUser.Id);
    }

    public async Task<bool> UserExistsAsync(string phoneNumber)
    {
        return await _userManager.Users.AnyAsync(u => u.PhoneNumber == phoneNumber);
    }

    public async Task<(bool Success, string? Error)> AssignRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null) return (false, "User not found.");

        var result = await _userManager.AddToRoleAsync(user, role);
        if (!result.Succeeded)
            return (false, string.Join(", ", result.Errors.Select(e => e.Description)));

        return (true, null);
    }

    public async Task<bool> IsUserActiveAsync(string phoneNumber)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        return user?.IsActive ?? false;
    }

    public async Task MarkPhoneAsConfirmedAsync(string phoneNumber)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber);
        if (user is not null)
        {
            user.PhoneNumberConfirmed = true;
            user.IsPhoneVerified = true;
            await _userManager.UpdateAsync(user);
        }
    }
}
