using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Application.Common.Models;
using Columbina.Domain.Entities;
using Cortex.Mediator.Commands;

namespace Columbina.Application.Features.Users.Commands.CreateUser;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, ApiResponse<Guid>>
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public CreateUserCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ApiResponse<Guid>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // hashing user's password
        var passwordHash = _passwordHasher.HashPassword(request.Password);
        // make new user's object
        var newUser = new User(request.FullName, request.Username, request.Email, passwordHash, request.Role);

        // call save user func via repository
        await _userRepository.AddAsync(newUser);

        // return success response
        return ApiResponse<Guid>.SuccessResult(newUser.Id, "Succes create new user");
    }
}