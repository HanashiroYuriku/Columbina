using Columbina.Application.Common.Interfaces.Repositories;
using FluentValidation;

namespace Columbina.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator(IUserRepository userRepository)
    {
        // add your validator
        RuleFor(v => v.FullName)
            .NotEmpty().WithMessage("Full name is Required")
            .MaximumLength(100).WithMessage("Maximum 100 Characters");

        RuleFor(v => v.Email)
            .NotEmpty().WithMessage("Email is Required")
            .EmailAddress().WithMessage("Your Email Not Valid")
            .MustAsync(async (email, CancellationToken) =>
            {
                var existingEmail = await userRepository.GetByEmailAsync(email);
                return existingEmail == null;
            }).WithMessage("Email Already Used");

        RuleFor(v => v.Username)
            .NotEmpty().WithMessage("Username is Required")
            .MinimumLength(3).WithMessage("Username Minimum 3 Characters.")
            .MaximumLength(50).WithMessage("Username Maximum 50 Characters.")
            .Matches(@"^[a-zA-Z0-9_.]+$")
            .MustAsync(async (username, CancellationToken) =>
            {
                var existingUsername = await userRepository.GetByUsernameAsync(username);
                return existingUsername == null;
            }).WithMessage("Username Already Used");

        RuleFor(v => v.Password)
            .NotEmpty().WithMessage("Password is Required")
            .MinimumLength(8).WithMessage("Password Miminum 8 Characters");
    }
}