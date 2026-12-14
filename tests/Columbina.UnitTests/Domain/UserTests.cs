using Columbina.Domain.Entities;
using Columbina.Domain.Enums;

namespace Columbina.UnitTests.Domain;

public class UserTests
{
    private static User NewUser() => new("Jane Doe", "jane", "jane@example.com", "hash", Role.User);

    [Fact]
    public void Constructor_SetsPropertiesAndGeneratesId()
    {
        var user = NewUser();

        Assert.NotEqual(Guid.Empty, user.Id);
        Assert.Equal("Jane Doe", user.FullName);
        Assert.Equal("jane", user.Username);
        Assert.Equal("jane@example.com", user.Email);
        Assert.Equal("hash", user.PasswordHash);
        Assert.Equal(Role.User, user.Role);
        Assert.False(user.IsDeleted);
        Assert.Null(user.RefreshToken);
    }

    [Fact]
    public void Constructor_GivesEachUserADifferentId()
    {
        Assert.NotEqual(NewUser().Id, NewUser().Id);
    }

    [Fact]
    public void UpdateRefreshToken_StoresTokenAndExpiry()
    {
        var user = NewUser();
        var expiry = new DateTime(2030, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        user.UpdateRefreshToken("token", expiry);

        Assert.Equal("token", user.RefreshToken);
        Assert.Equal(expiry, user.RefreshTokenExpiryTime);
    }

    [Fact]
    public void RevokeRefreshToken_ClearsTokenAndExpiry()
    {
        var user = NewUser();
        user.UpdateRefreshToken("token", DateTime.UtcNow.AddDays(1));

        user.RevokeRefreshToken();

        Assert.Null(user.RefreshToken);
        Assert.Null(user.RefreshTokenExpiryTime);
    }

    [Fact]
    public void MarkAsDeleted_SetsDeletedFlagAndAudit()
    {
        var user = NewUser();

        user.MarkAsDeleted("admin");

        Assert.True(user.IsDeleted);
        Assert.Equal("admin", user.UpdatedBy);
    }
}
