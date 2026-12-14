using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Features.Auth.Commands;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using Columbina.Domain.Exceptions;
using NSubstitute;

namespace Columbina.UnitTests.Application.Auth;

public class LoginCommandHandlerTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
    private readonly IDbTransactionManager _txManager = Substitute.For<IDbTransactionManager>();
    private readonly LoginCommandHandler _handler;
    private readonly User _user = new("Jane Doe", "jane", "jane@example.com", "hash", Role.User);

    public LoginCommandHandlerTests()
    {
        _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns((User?)null);
        _userRepository.GetByEmailAsync("jane@example.com", Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns(_user);
        _passwordHasher.VerifyPassword("correct", "hash").Returns(true);
        _jwtTokenGenerator.GenerateToken(_user).Returns(new AuthResult("access", "refresh", 7));

        _handler = new LoginCommandHandler(_userRepository, _passwordHasher, _jwtTokenGenerator, _txManager);
    }

    [Fact]
    public async Task Handle_ValidCredentials_StoresRefreshTokenAndReturnsTokens()
    {
        var ct = TestContext.Current.CancellationToken;

        var result = await _handler.Handle(new LoginCommand("jane@example.com", "correct"), ct);

        Assert.Equal(new AuthResult("access", "refresh", 7), result);
        Assert.Equal("refresh", _user.RefreshToken);
        Assert.InRange(_user.RefreshTokenExpiryTime!.Value, DateTime.UtcNow.AddDays(7).AddMinutes(-1), DateTime.UtcNow.AddDays(7));
        await _txManager.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task Handle_UnknownEmail_ThrowsUnauthorized()
    {
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginCommand("nobody@example.com", "correct"), TestContext.Current.CancellationToken));

        await _txManager.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_WrongPassword_ThrowsUnauthorized()
    {
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new LoginCommand("jane@example.com", "wrong"), TestContext.Current.CancellationToken));

        Assert.Null(_user.RefreshToken);
        await _txManager.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
