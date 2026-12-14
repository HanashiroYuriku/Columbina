using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Features.Users.Queries;
using Columbina.Domain.Entities;
using Columbina.Domain.Enums;
using Columbina.Domain.Exceptions;
using NSubstitute;

namespace Columbina.UnitTests.Application.Users;

public class GetUserByIdQueryHandlerTests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly GetUserByIdQueryHandler _handler;

    public GetUserByIdQueryHandlerTests()
    {
        _handler = new GetUserByIdQueryHandler(_userRepository);
    }

    [Fact]
    public async Task Handle_UserExists_ReturnsResponse()
    {
        var user = new User("Jane Doe", "jane", "jane@example.com", "hash", Role.Admin);
        _userRepository.GetByIdAsync(user.Id, Arg.Any<CancellationToken>(), Arg.Any<bool>()).Returns(user);

        var response = await _handler.Handle(new GetUserByIdQuery(user.Id), TestContext.Current.CancellationToken);

        Assert.Equal(new GetUserByIdResponse(user.Id, "Jane Doe", "jane", "jane@example.com", "Admin"), response);
    }

    [Fact]
    public async Task Handle_UserMissing_ThrowsNotFound()
    {
        _userRepository.GetByIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>(), Arg.Any<bool>())
            .Returns((User?)null);

        await Assert.ThrowsAsync<NotFoundException>(() =>
            _handler.Handle(new GetUserByIdQuery(Guid.NewGuid()), TestContext.Current.CancellationToken));
    }
}
