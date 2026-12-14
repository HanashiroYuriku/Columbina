using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Features.Auth.Commands;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using Columbina.Domain.Exceptions;
using NSubstitute;

namespace Columbina.UnitTests.Application.Auth;

public class RefreshTokenHandlerTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IJwtTokenGenerator _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
    private readonly IDbTransactionManager _txManager = Substitute.For<IDbTransactionManager>();
    private readonly RefreshTokenHandler _handler;
    private readonly User _user = new("Jane Doe", "jane", "jane@example.com", "hash", Role.User);

    public RefreshTokenHandlerTests()
    {
        _userRepository.GetUserByRefreshToken(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns((User?)null);
        _userRepository.GetUserByRefreshToken("old", Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns(_user);
        _jwtTokenGenerator.GenerateToken(_user).Returns(new AuthResult("access", "new", 7));

        _handler = new RefreshTokenHandler(_userRepository, _jwtTokenGenerator, _txManager);
    }

    [Fact]
    public async Task Handle_ValidToken_RotatesRefreshToken()
    {
        var ct = TestContext.Current.CancellationToken;
        _user.UpdateRefreshToken("old", DateTime.UtcNow.AddDays(1));

        var result = await _handler.Handle(new RefreshTokenCommand("old"), ct);

        Assert.Equal("access", result.AccessToken);
        Assert.Equal("new", _user.RefreshToken);
        Assert.True(_user.RefreshTokenExpiryTime > DateTime.UtcNow.AddDays(6));
        await _txManager.Received(1).SaveChangesAsync(ct);
    }

    [Fact]
    public async Task Handle_UnknownToken_ThrowsUnauthorized()
    {
        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshTokenCommand("unknown"), TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Handle_ExpiredToken_ThrowsUnauthorizedAndKeepsToken()
    {
        _user.UpdateRefreshToken("old", DateTime.UtcNow.AddMinutes(-1));

        await Assert.ThrowsAsync<UnauthorizedException>(() =>
            _handler.Handle(new RefreshTokenCommand("old"), TestContext.Current.CancellationToken));

        Assert.Equal("old", _user.RefreshToken);
        await _txManager.DidNotReceive().SaveChangesAsync(Arg.Any<CancellationToken>());
    }
}
