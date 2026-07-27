using Columbina.Application.Common.Behaviors;
using FluentValidation;
using MediatR;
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

            // register logging
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>)); //logging first, then validation
            // register validation behavior as pipeline
            config.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });
        // register all validators from Fluent Validation automaticly
        services.AddValidatorsFromAssembly(assembly);

        return services;
    }
}