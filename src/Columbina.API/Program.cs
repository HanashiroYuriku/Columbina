using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Columbina.Api.Extensions;
using Columbina.Api.Handlers;
using Columbina.Api.Middlewares;
using Columbina.Application;
using Columbina.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;

// Setup Serilog Logging
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console().CreateBootstrapLogger();

try
{
    Log.Information("[START] Start Columbina API");
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
    .ReadFrom.Configuration(context.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext());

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
    builder.Services.AddSwaggerConfiguration();
    builder.Services.AddHealthChecks();

    // Add Global Exception Handler
    builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    builder.Services.AddProblemDetails();

    builder.Services.AddHealthChecks();

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(opt =>
        {
            opt.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
                ValidAudience = builder.Configuration["JwtSettings:Audience"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:Secret"]!)
                )
            };
            opt.EventsType = typeof(JwtMiddleware);
        }
    );

    builder.Services.AddSingleton<JwtMiddleware>();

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

    app.UseAuthentication();
    app.UseAuthorization();
    app.UseMiddleware<RequestLoggingMiddleware>();
    
    app.MapControllers();
    app.MapHealthChecks("/api/health");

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