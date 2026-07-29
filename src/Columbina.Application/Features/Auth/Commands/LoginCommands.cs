using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Common.Models;
using Columbina.Domain.Exceptions;
using Cortex.Mediator.Commands;
using FluentValidation;

namespace Columbina.Application.Features.Auth.Commands;

// DTO
public record AuthResult (
    string AccessToken,
    string RefreshToken
);

// Query
public record LoginCommand(string Email, string Password) : ICommand<AuthResult>;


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

public class LoginCommandHandler : ICommandHandler<LoginCommand, AuthResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IDbTransactionManager _dbTxManager;

    public LoginCommandHandler(
        IUserRepository userRepository, 
        IPasswordHasher passwordHasher, 
        IJwtTokenGenerator jwtTokenGenerator, 
        IDbTransactionManager dbTxManager)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtTokenGenerator = jwtTokenGenerator;
        _dbTxManager = dbTxManager;
    }

    public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        // find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedException("Email or Password Invalid");
        }

        var authResult = _jwtTokenGenerator.GenerateToken(user);

        var refreshTokenExipryTime = DateTime.UtcNow.AddDays(7);

        user.UpdateRefreshToken(authResult.RefreshToken, refreshTokenExipryTime);

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _dbTxManager.SaveChangesAsync(cancellationToken);

        return authResult;
    }
}