using System.Net;
using System.Net.Http.Json;
using Columbina.IntegrationTests.Support;

namespace Columbina.IntegrationTests.Auth;

[Collection(ApiTestGroup.Name)]
public class AuthEndpointsTests
{
    private readonly ApiFactory _factory;

    public AuthEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_SeededAdmin_ReturnsAccessTokenAndRefreshCookie()
    {
        var client = _factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = ApiFactory.AdminEmail, password = ApiFactory.AdminPassword },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await TestData.ReadJsonAsync(response);
        Assert.False(string.IsNullOrEmpty(body.GetProperty("accessToken").GetString()));

        var cookie = Assert.Single(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("refreshToken=", StringComparison.Ordinal));
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Login_WrongPassword_Returns401ProblemDetails()
    {
        var client = _factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = ApiFactory.AdminEmail, password = "Wr0ng!Password" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var body = await TestData.ReadJsonAsync(response);
        Assert.Equal(401, body.GetProperty("status").GetInt32());
    }

    [Fact]
    public async Task Login_EmptyBody_Returns400WithFieldErrors()
    {
        var client = _factory.CreateHttpsClient();

        var response = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = "", password = "" },
            TestContext.Current.CancellationToken);

        // E4 changes rule violations to 422
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var errors = (await TestData.ReadJsonAsync(response)).GetProperty("errors");
        Assert.True(errors.TryGetProperty("email", out _));
        Assert.True(errors.TryGetProperty("password", out _));
    }

    [Fact]
    public async Task Refresh_WithCookieFromLogin_RotatesRefreshToken()
    {
        var ct = TestContext.Current.CancellationToken;
        // the client keeps cookies, so the refresh token from login is sent back
        var client = _factory.CreateHttpsClient();
        await TestData.LoginAsync(client, ApiFactory.AdminEmail, ApiFactory.AdminPassword);

        var first = await client.PostAsync("/api/v1/auth/refresh", null, ct);
        var second = await client.PostAsync("/api/v1/auth/refresh", null, ct);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.False(string.IsNullOrEmpty((await TestData.ReadJsonAsync(second)).GetProperty("accessToken").GetString()));
    }

    [Fact]
    public async Task Refresh_ReusedOldToken_Returns401()
    {
        var ct = TestContext.Current.CancellationToken;
        var client = _factory.CreateHttpsClient();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login",
            new { email = ApiFactory.AdminEmail, password = ApiFactory.AdminPassword }, ct);
        var oldCookie = login.Headers.GetValues("Set-Cookie").Single(c => c.StartsWith("refreshToken=", StringComparison.Ordinal)).Split(';')[0];

        // rotate once, then try the old token again from a client without cookies
        Assert.Equal(HttpStatusCode.OK, (await client.PostAsync("/api/v1/auth/refresh", null, ct)).StatusCode);
        var replay = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/refresh");
        replay.Headers.Add("Cookie", oldCookie);
        var response = await _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false })
            .SendAsync(replay, ct);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Refresh_WithoutCookie_Returns401()
    {
        var client = _factory.CreateHttpsClient();

        var response = await client.PostAsync("/api/v1/auth/refresh", null, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }
}
