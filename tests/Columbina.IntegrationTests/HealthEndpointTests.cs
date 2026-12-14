using System.Net;
using Columbina.IntegrationTests.Support;

namespace Columbina.IntegrationTests;

[Collection(ApiTestGroup.Name)]
public class HealthEndpointTests
{
    private readonly ApiFactory _factory;

    public HealthEndpointTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Health_DatabaseUp_ReturnsHealthy()
    {
        var response = await _factory.CreateHttpsClient().GetAsync("/api/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", (await TestData.ReadJsonAsync(response)).GetProperty("status").GetString());
    }
}
