using Columbina.Domain.Entities;

namespace Columbina.Application.Common.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}