namespace Columbina.Application.Common.Models;

public record AuthResult (
    string AccessToken,
    string RefreshToken
);