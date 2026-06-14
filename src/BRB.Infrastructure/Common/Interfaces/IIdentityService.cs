namespace BRB.Application.Common.Interfaces;

public interface IIdentityService
{
    Task<(bool Success, string? Error, Guid? UserId)> CreateUserAsync(string phoneNumber, string fullName, string role);
    Task<bool> UserExistsAsync(string phoneNumber);
    Task<(bool Success, string? Error)> AssignRoleAsync(Guid userId, string role);
    Task<bool> IsUserActiveAsync(string phoneNumber);
    Task MarkPhoneAsConfirmedAsync(string phoneNumber);
}
