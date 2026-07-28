using Columbina.Domain.Common;
using Columbina.Domain.Enums;

namespace Columbina.Domain.Entities;


public class User : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public RoleEnum Role { get; set; }

    // Auth
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    // Empty Constructor for Entity Framework Core
    protected User(){}

    // Constructor for create new User
    public User(string fullName, string username, string email, string passwordHash, RoleEnum role)
    {
        FullName = fullName;
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
    }

    public void UpdateRefreshToken(string token, DateTime expTime)
    {
        RefreshToken = token;
        RefreshTokenExpiryTime = expTime;
    }

    public void RevokeRefreshToken()
    {
        RefreshToken = null;
        RefreshTokenExpiryTime = null;
    }
}