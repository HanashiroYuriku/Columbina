using System.Text.Json;
using System.Text.Json.Serialization;
using Columbina.Api.Handlers;
using Columbina.Application;
using Columbina.Infrastructure;
using Serilog;

// Setup Serilog Logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console().CreateBootstrapLogger();

try
{
    Log.Information("[START] Start Columbina API");
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // Add layer services
    builder.Services.AddApplicationServices();
    builder.Services.AddInfrastructureServices(builder.Configuration);

    // Add API Services
    builder.Services.AddControllers()
        .AddJsonOptions(opt =>
        {
            // Make sure will return json with camel case format
            opt.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
            opt.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            // Return value of enum
            opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        });
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
    builder.Services.AddHealthChecks();

    // Add Global Exception Handler
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    // Build builder
    var app = builder.Build();

    // Configure HTTP Pipeline
    app.UseExceptionHandler();

    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health");

    app.Lifetime.ApplicationStarted.Register(() =>
    {
        Log.Information("Columbina API is running on port: {Urls}", string.Join(", ", app.Urls));
    });

    app.Run();
}
catch (Exception e)
{
    Log.Fatal("[ERROR] Failed to start server: {err}", e);
}
finally
{
    Log.CloseAndFlush();
}