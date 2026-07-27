using Columbina.Application.Common.Behaviors;
using Cortex.Mediator.Commands;
using Cortex.Mediator.DependencyInjection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Columbina.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        
        // register all validators from Fluent Validation automaticly
        services.AddValidatorsFromAssembly(assembly);

        // register cortex
        services.AddCortexMediator(new[] { typeof(DependencyInjection) });

        services.AddTransient(typeof(ICommandPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        services.AddTransient(typeof(ICommandPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        
        return services;
    }
}