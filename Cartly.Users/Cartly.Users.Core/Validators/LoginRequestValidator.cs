using Cartly.Users.Core.DTO;
using FluentValidation;

namespace Cartly.Users.Core.Validators;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(request => request.Email).NotEmpty().WithMessage("The email is required")
            .EmailAddress().WithMessage("This is not valid email");
        RuleFor(request => request.Password).NotEmpty().WithMessage("The password is required");
    }
}