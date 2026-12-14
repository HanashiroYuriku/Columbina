using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Features.Users.Commands;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using NSubstitute;

namespace Columbina.UnitTests.Application.Users;

public class CreateUserCommandValidatorTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly CreateUserCommandValidator _validator;

    public CreateUserCommandValidatorTests()
    {
        // no existing user by default
        _userRepository.GetByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns((User?)null);
        _userRepository.GetByUsernameAsync(Arg.Any<string>(), Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns((User?)null);

        _validator = new CreateUserCommandValidator(_userRepository);
    }

    private static CreateUserCommand ValidCommand() =>
        new("Jane Doe", "jane.doe", "jane@example.com", "Str0ng!Pass", "User");

    private async Task<string[]> ErrorsFor(CreateUserCommand command)
    {
        var result = await _validator.ValidateAsync(command, TestContext.Current.CancellationToken);
        return result.Errors.Select(e => e.PropertyName).ToArray();
    }

    [Fact]
    public async Task ValidCommand_Passes()
    {
        Assert.Empty(await ErrorsFor(ValidCommand()));
    }

    [Fact]
    public async Task EmailAlreadyUsed_Fails()
    {
        _userRepository.GetByEmailAsync("jane@example.com", Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns(new User("Other", "other", "jane@example.com", "hash", Role.User));

        Assert.Contains(nameof(CreateUserCommand.Email), await ErrorsFor(ValidCommand()));
    }

    [Fact]
    public async Task UsernameAlreadyUsed_Fails()
    {
        _userRepository.GetByUsernameAsync("jane.doe", Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns(new User("Other", "jane.doe", "other@example.com", "hash", Role.User));

        Assert.Contains(nameof(CreateUserCommand.Username), await ErrorsFor(ValidCommand()));
    }

    [Fact]
    public async Task EmailLongerThanColumn_Fails()
    {
        // Users.Email is varchar(150)
        var email = new string('a', 140) + "@example.com";

        Assert.Contains(nameof(CreateUserCommand.Email), await ErrorsFor(ValidCommand() with { Email = email }));
    }

    [Theory]
    [InlineData("")]
    [InlineData("not-an-email")]
    public async Task InvalidEmail_Fails(string email)
    {
        Assert.Contains(nameof(CreateUserCommand.Email), await ErrorsFor(ValidCommand() with { Email = email }));
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("Jane")]
    [InlineData("jane1")]
    [InlineData("jane doe")]
    public async Task InvalidUsername_Fails(string username)
    {
        Assert.Contains(nameof(CreateUserCommand.Username), await ErrorsFor(ValidCommand() with { Username = username }));
    }

    [Theory]
    [InlineData("Sh0rt!")]
    [InlineData("nouppercase1!")]
    [InlineData("NOLOWERCASE1!")]
    [InlineData("NoNumber!!")]
    [InlineData("NoSpecial123")]
    public async Task WeakPassword_Fails(string password)
    {
        Assert.Contains(nameof(CreateUserCommand.Password), await ErrorsFor(ValidCommand() with { Password = password }));
    }

    [Theory]
    [InlineData("admin")]
    [InlineData("USER")]
    public async Task RoleName_IsCaseInsensitive(string role)
    {
        Assert.Empty(await ErrorsFor(ValidCommand() with { Role = role }));
    }

    [Theory]
    [InlineData("")]
    [InlineData("SuperAdmin")]
    public async Task UnknownRole_Fails(string role)
    {
        Assert.Contains(nameof(CreateUserCommand.Role), await ErrorsFor(ValidCommand() with { Role = role }));
    }
}
