using Columbina.Application.Common.Interfaces.Authentication;
using Columbina.Infrastructure.Authentication;
using Columbina.Infrastructure.Data;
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
        // register Pomelo
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        });

        // register Password Hash
        services.AddScoped<IPasswordHasher, BycryptPasswordHasher>();
        return services;
    }
}