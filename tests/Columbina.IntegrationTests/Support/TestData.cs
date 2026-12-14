using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Columbina.IntegrationTests.Support;

public static class TestData
{
    public const string ValidPassword = "Str0ng!Pass";

    // Usernames only allow lower case letters, '.' and '_', so map a GUID's hex digits to letters a-p
    public static string UniqueUsername() =>
        "user_" + string.Concat(Guid.NewGuid().ToString("N")[..12].Select(c => (char)('a' + Convert.ToInt32(c.ToString(), 16))));

    public static async Task<string> LoginAsync(HttpClient client, string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password }, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        return body.RootElement.GetProperty("accessToken").GetString()!;
    }

    public static async Task<HttpClient> AdminClientAsync(ApiFactory factory)
    {
        var client = factory.CreateHttpsClient();
        var token = await LoginAsync(client, ApiFactory.AdminEmail, ApiFactory.AdminPassword);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    // Creates a user through the API as admin and returns its id and email
    public static async Task<(Guid Id, string Email)> CreateUserAsync(HttpClient adminClient, string role = "User")
    {
        var username = UniqueUsername();
        var email = $"{username}@integration.test";

        var response = await adminClient.PostAsJsonAsync("/api/v1/user", new
        {
            fullName = "Integration User",
            username,
            email,
            password = ValidPassword,
            role
        }, TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        return (body.RootElement.GetProperty("id").GetGuid(), email);
    }

    public static async Task<JsonElement> ReadJsonAsync(HttpResponseMessage response)
    {
        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        return body.RootElement.Clone();
    }
}
