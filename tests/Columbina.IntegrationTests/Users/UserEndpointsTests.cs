using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Columbina.IntegrationTests.Support;

namespace Columbina.IntegrationTests.Users;

[Collection(ApiTestGroup.Name)]
public class UserEndpointsTests
{
    private readonly ApiFactory _factory;

    public UserEndpointsTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Create_AsAdmin_Returns201AndUserCanBeFetched()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await TestData.AdminClientAsync(_factory);
        var username = TestData.UniqueUsername();

        var create = await admin.PostAsJsonAsync("/api/v1/user", new
        {
            fullName = "Jane Doe",
            username,
            email = $"{username}@integration.test",
            password = TestData.ValidPassword,
            role = "User"
        }, ct);

        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        Assert.NotNull(create.Headers.Location);

        var get = await admin.GetAsync(create.Headers.Location, ct);
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        var user = await TestData.ReadJsonAsync(get);
        Assert.Equal(username, user.GetProperty("username").GetString());
        Assert.Equal("User", user.GetProperty("role").GetString());
        Assert.False(user.TryGetProperty("passwordHash", out _));
    }

    [Fact]
    public async Task Create_DuplicateEmail_Returns400()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await TestData.AdminClientAsync(_factory);
        var (_, email) = await TestData.CreateUserAsync(admin);

        var response = await admin.PostAsJsonAsync("/api/v1/user", new
        {
            fullName = "Copy",
            username = TestData.UniqueUsername(),
            email,
            password = TestData.ValidPassword,
            role = "User"
        }, ct);

        // validator rule today; E5 (L2) moves uniqueness to the database and returns 409
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True((await TestData.ReadJsonAsync(response)).GetProperty("errors").TryGetProperty("email", out _));
    }

    [Fact]
    public async Task Create_WithoutToken_Returns401()
    {
        var response = await _factory.CreateHttpsClient()
            .PostAsJsonAsync("/api/v1/user", new { }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Create_AsUserRole_Returns403()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await TestData.AdminClientAsync(_factory);
        var (_, email) = await TestData.CreateUserAsync(admin, role: "User");
        var client = _factory.CreateHttpsClient();
        var token = await TestData.LoginAsync(client, email, TestData.ValidPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var response = await client.PostAsJsonAsync("/api/v1/user", new
        {
            fullName = "Sneaky Admin",
            username = TestData.UniqueUsername(),
            email = "sneaky@integration.test",
            password = TestData.ValidPassword,
            role = "Admin"
        }, ct);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownId_Returns404ProblemDetails()
    {
        var admin = await TestData.AdminClientAsync(_factory);

        var response = await admin.GetAsync($"/api/v1/user/{Guid.NewGuid()}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        var problem = await TestData.ReadJsonAsync(response);
        Assert.Equal(404, problem.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrEmpty(problem.GetProperty("title").GetString()));
    }

    [Fact]
    public async Task GetAll_ReturnsRequestedPage()
    {
        var ct = TestContext.Current.CancellationToken;
        var admin = await TestData.AdminClientAsync(_factory);
        // the admin plus these two guarantee at least 3 users
        await TestData.CreateUserAsync(admin);
        await TestData.CreateUserAsync(admin);

        var response = await admin.GetAsync("/api/v1/user?pageNumber=1&pageSize=2", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await TestData.ReadJsonAsync(response);
        Assert.Equal(2, page.GetProperty("items").GetArrayLength());
        Assert.Equal(1, page.GetProperty("pageNumber").GetInt32());
        Assert.Equal(2, page.GetProperty("pageSize").GetInt32());
        Assert.True(page.GetProperty("totalCount").GetInt32() >= 3);
        Assert.True(page.GetProperty("hasNextPage").GetBoolean());
    }
}
