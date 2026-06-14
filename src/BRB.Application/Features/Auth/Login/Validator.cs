using FluentValidation;

namespace BRB.Application.Features.Auth.Login;

public sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^01[0-9]{9}$")
            .WithMessage("Phone number must be a valid Egyptian number.");
    }
}
