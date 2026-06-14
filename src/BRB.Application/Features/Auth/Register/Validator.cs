using FluentValidation;

namespace BRB.Application.Features.Auth.Register;

public sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^01[0-9]{9}$")
            .WithMessage("Phone number must be a valid Egyptian number (e.g., 01012345678).");

        RuleFor(x => x.Role)
            .NotEmpty()
            .Must(r => r is "customer" or "barber" or "admin")
            .WithMessage("Role must be customer, barber, or admin.");
    }
}
