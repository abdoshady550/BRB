namespace BRB.Application.Common.Interfaces;

public interface IAppUser
{
    Guid Id { get; }
    string? UserName { get; }
    string? PhoneNumber { get; }
    string FullName { get; set; }
    string? RefreshToken { get; set; }
    DateTime? RefreshTokenExpiryAtUtc { get; set; }
    bool IsPhoneVerified { get; set; }
    bool IsActive { get; set; }
    bool PhoneNumberConfirmed { get; set; }
    Guid? DomainUserId { get; set; }
}
