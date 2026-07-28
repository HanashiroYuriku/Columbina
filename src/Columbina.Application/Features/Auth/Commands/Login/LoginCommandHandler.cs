using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Common.Models;
using Columbina.Domain.Exceptions;
using Cortex.Mediator.Commands;

namespace Columbina.Application.Features.Auth.Commands.Login;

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