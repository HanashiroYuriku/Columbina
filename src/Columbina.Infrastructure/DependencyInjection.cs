using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Application.Common.Interfaces.Repositories;
using Columbina.Infrastructure.Authentication;
using Columbina.Infrastructure.Data;
using Columbina.Infrastructure.Data.Repositories;
using Columbina.Infrastructure.Data.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Columbina.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // === Pomelo MySQL
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        // Server version comes from configuration (e.g. "8.4.0-mysql") instead of ServerVersion.AutoDetect,
        // which opens a database connection every time DbContext options are built and fails when the database is down
        var serverVersion = ServerVersion.Parse(
            configuration["Database:ServerVersion"]
            ?? throw new InvalidOperationException("Database:ServerVersion is not configured (e.g. \"8.4.0-mysql\")"));
        // register Pomelo
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySql(connectionString, serverVersion);
        });

        // register Password Hash
        services.AddScoped<IPasswordHasher, BycryptPasswordHasher>();
        // register user repository
        services.AddScoped<IUserRepository, UserRepository>();
        // register JWT Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));
        // register JWT Generator
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
        // register Database Transaction Manager
        services.AddScoped<IDbTransactionManager, DbTransactionManager>();
        // register first admin seeder
        services.Configure<AdminSeedSettings>(configuration.GetSection(AdminSeedSettings.SectionName));
        services.AddScoped<AdminSeeder>();

        return services;
    }
}
