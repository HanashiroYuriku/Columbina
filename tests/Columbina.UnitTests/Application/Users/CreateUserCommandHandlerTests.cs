using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Features.Users.Commands;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using NSubstitute;

namespace Columbina.UnitTests.Application.Users;

public class CreateUserCommandHandlerTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly IDbTransactionManager _txManager = Substitute.For<IDbTransactionManager>();
    private readonly CreateUserCommandHandler _handler;

    public CreateUserCommandHandlerTests()
    {
        _passwordHasher.HashPassword("Str0ng!Pass").Returns("hashed");
        _handler = new CreateUserCommandHandler(_userRepository, _passwordHasher, _txManager);
    }

    [Fact]
    public async Task Handle_AddsUserWithHashedPasswordAndSaves()
    {
        var ct = TestContext.Current.CancellationToken;
        var command = new CreateUserCommand("Jane Doe", "jane", "jane@example.com", "Str0ng!Pass", "admin");

        var id = await _handler.Handle(command, ct);

        _userRepository.Received(1).Add(Arg.Is<User>(u =>
            u.Id == id
            && u.FullName == "Jane Doe"
            && u.Username == "jane"
            && u.Email == "jane@example.com"
            && u.PasswordHash == "hashed"
            && u.Role == Role.Admin));
        await _txManager.Received(1).SaveChangesAsync(ct);
    }
}
