using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Columbina.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        // register MediatR
        services.AddMediatR(config =>
        {
            config.RegisterServicesFromAssembly(assembly);
        });
        // register all validators from Fluent Validation automaticly
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}