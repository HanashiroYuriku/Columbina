using Columbina.Application.Common.Models;
using Cortex.Mediator.Commands;

namespace Columbina.Application.Features.Users.Commands.Login;

public record LoginCommand(string Email, string Password) : ICommand<AuthResult>;