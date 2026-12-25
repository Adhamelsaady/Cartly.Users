using Cartly.Users.Core.DTO;
using FluentValidation;

namespace Cartly.Users.Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().WithMessage("The email is required")
            .EmailAddress().WithMessage("This is not valid email");
        RuleFor(request => request.Password).NotEmpty().WithMessage("The password is required");
        RuleFor(request => request.PersonName).NotEmpty().WithMessage("Name is required")
            .MaximumLength(50);
        RuleFor(request => request.Gender).IsInEnum().WithMessage("Invalid gender option");
    }
}