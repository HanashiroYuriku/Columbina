using Columbina.Application.Common.Models;
using Cortex.Mediator.Commands;

namespace Columbina.Application.Features.Users.Commands.CreateUser;

// IRequest indicates this is a message for MediatR
// ApiResponse<Guid> is a expected response (return user's id)
public record CreateUserCommand(string FullName, string Username, string Email, string Password) : ICommand<ApiResponse<Guid>>;