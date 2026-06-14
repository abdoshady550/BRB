using BRB.Domain.Common.Enums;
using BRB.Domain.Common.ValueObjects;
using BRB.SharedKernel;

namespace BRB.Domain.Aggregates.User;

public sealed class User : AggregateRoot
{
    public string FullName { get; private set; }
    public PhoneNumber PhoneNumber { get; private set; }
    public string? Email { get; private set; }
    public UserRole Role { get; private set; }
    public bool IsPhoneVerified { get; private set; }
    public bool IsActive { get; private set; }
    public string? ProfileImageUrl { get; private set; }

    private User() { }

    public User(string fullName, PhoneNumber phoneNumber, UserRole role)
    {
        Guard.AgainstEmptyString(fullName, nameof(fullName));
        FullName = fullName;
        PhoneNumber = phoneNumber;
        Role = role;
        IsPhoneVerified = false;
        IsActive = true;
    }

    public void VerifyPhone()
    {
        IsPhoneVerified = true;
        MarkUpdated();
    }

    public void UpdateProfile(string fullName, string? email)
    {
        Guard.AgainstEmptyString(fullName, nameof(fullName));
        FullName = fullName;
        Email = email;
        MarkUpdated();
    }

    public void UpdateProfileImage(string imageUrl)
    {
        ProfileImageUrl = imageUrl;
        MarkUpdated();
    }

    public void Deactivate()
    {
        IsActive = false;
        MarkUpdated();
    }

    public void Activate()
    {
        IsActive = true;
        MarkUpdated();
    }
}
