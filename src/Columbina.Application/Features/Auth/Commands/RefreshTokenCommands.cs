using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Domain.Exceptions;
using Cortex.Mediator.Commands;
using FluentValidation;

namespace Columbina.Application.Features.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : ICommand<AuthResult>;

public class RequestTokenValidator : AbstractValidator<RefreshTokenCommand>
{
    public RequestTokenValidator()
    {
        RuleFor(v => v.RefreshToken)
            .NotEmpty().WithMessage("Refresh Token is Empty");
    }
}


public class RefreshTokenHandler : ICommandHandler<RefreshTokenCommand, AuthResult>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IDbTransactionManager _txManager;

    public RefreshTokenHandler(IUserRepository userRepository, IJwtTokenGenerator jwtTokenGenerator, IDbTransactionManager txManager)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
        _txManager = txManager;
    }

    public async Task<AuthResult> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetUserByRefreshToken(command.RefreshToken, cancellationToken) 
            ?? throw new UnauthorizedException("Invalid Refresh Token");
        
        if (DateTime.UtcNow > user.RefreshTokenExpiryTime)
        {
            throw new UnauthorizedException("Expired Refresh Token");
        }
        Console.WriteLine($"============== Handler/Service {user.RefreshToken}");

        var authResult = _jwtTokenGenerator.GenerateToken(user);

        user.UpdateRefreshToken(
            token: authResult.RefreshToken,
            expTime: DateTime.UtcNow.AddDays(7)
        );

        await _userRepository.UpdateAsync(user, cancellationToken);
        await _txManager.SaveChangesAsync();

        return authResult;
    }
}