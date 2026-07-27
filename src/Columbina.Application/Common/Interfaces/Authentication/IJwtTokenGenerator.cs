using Columbina.Application.Common.Models;
using Columbina.Domain.Entities;

namespace Columbina.Application.Common.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    AuthResult GenerateToken(User user);
}