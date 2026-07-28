using Columbina.Application.Common.Models;
using Columbina.Domain.Enums;
using Cortex.Mediator.Commands;

namespace Columbina.Application.Features.Users.Commands.CreateUser;

// IRequest indicates this is a message for Coxter Mediator
// ApiResponse<Guid> is a expected response (return user's id)
public record CreateUserCommand(string FullName, string Username, string Email, string Password, RoleEnum Role) : ICommand<ApiResponse<Guid>>;