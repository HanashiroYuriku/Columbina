using Columbina.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Testcontainers.MySql;

namespace Columbina.IntegrationTests.Support;

// Runs the real API (full HTTP pipeline) against a throwaway MySQL container.
// One instance is shared by every test class in the "Api" collection, so tests must not depend on a clean database:
// create your own data with unique names (see TestData).
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    public const string ServerVersion = "8.4.0-mysql";
    public const string AdminEmail = "admin@integration.test";
    public const string AdminPassword = "Adm1n!Password";

    private readonly MySqlContainer _mySql = new MySqlBuilder("mysql:8.4").Build();

    public async ValueTask InitializeAsync()
    {
        await _mySql.StartAsync();

        // Apply the migrations before the host starts, so the admin seeder (run at startup) finds the schema
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseMySql(_mySql.GetConnectionString(), Microsoft.EntityFrameworkCore.ServerVersion.Parse(ServerVersion))
            .Options;
        await using var context = new ApplicationDbContext(options);
        await context.Database.MigrateAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // UseSetting (not ConfigureAppConfiguration) because Program.cs reads these before the app is built
        builder.UseSetting("ConnectionStrings:DefaultConnection", _mySql.GetConnectionString());
        builder.UseSetting("Database:ServerVersion", ServerVersion);
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", AdminPassword);
    }

    // The refresh token cookie is Secure, so the client must use https to send it back
    public HttpClient CreateHttpsClient() =>
        CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _mySql.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class ApiTestGroup : ICollectionFixture<ApiFactory>
{
    public const string Name = "Api";
}
