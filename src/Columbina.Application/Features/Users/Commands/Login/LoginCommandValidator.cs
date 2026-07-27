using FluentValidation;

namespace Columbina.Application.Features.Users.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is Required");

        RuleFor(v => v.Password)
            .NotEmpty().WithMessage("Password is Required");
    }
}