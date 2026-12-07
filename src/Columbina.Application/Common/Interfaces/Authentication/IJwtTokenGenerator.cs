using Columbina.Application.Features.Auth.Commands;
using Columbina.Domain.Entities;

namespace Columbina.Application.Common.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    // Generate token interface
    AuthResult GenerateToken(User user);
}
