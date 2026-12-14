using System.Globalization;
using Columbina.Api.Extensions;
using Columbina.Api.Middlewares;
using Columbina.Application;
using Columbina.Infrastructure;
using Columbina.Infrastructure.Data.Seeding;
using Serilog;

// Setup Serilog Logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console(formatProvider: CultureInfo.InvariantCulture).CreateBootstrapLogger();

try
{
    Log.Information("[START] Start Columbina API");
    var builder = WebApplication.CreateBuilder(args);
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

    // Serilog Extension
    builder.AddSerilogConfiguration();

    // Add services/application layer
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);

    // Add api layer
    builder.Services.AddApiServices(builder.Configuration);

    builder.Services.AddHealthChecks()
        .AddMySql(connectionString!, name: "database");

    // Build builder
    var app = builder.Build();

    // Seed the first admin account. A failure (e.g. database down) is logged but doesn't stop the API
    try
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AdminSeeder>().SeedAsync();
    }
    catch (Exception e)
    {
        Log.Error(e, "[ERROR] Failed to seed the first admin account");
    }

    // Configure HTTP Pipeline
    app.UseExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    else
    {
        app.UseHttpsRedirection();
    }

    app.UseCors(CorsSetup.PolicyName);

    app.UseAuthentication();
    app.UseMiddleware<RequestLoggingMiddleware>();
    app.UseAuthorization();

    app.MapControllers();
    app.MapCustomHealthChecks();

    app.Lifetime.ApplicationStarted.Register(() =>
    {
        Log.Information("Columbina API is running on port: {Urls}", string.Join(", ", app.Urls));
    });

    app.Run();
}
catch (HostAbortedException) { }
catch (Exception e)
{
    Log.Fatal("[ERROR] Failed to start server: {err}", e);
}
finally
{
    Log.CloseAndFlush();
}

// Exposes the entry point to WebApplicationFactory<Program> in the integration tests
public partial class Program;
