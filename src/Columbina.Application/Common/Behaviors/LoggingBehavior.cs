using System.Diagnostics;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace Columbina.Application.Common.Behaviors;

public class LoggingBehavior<TCommand, TResponse> : ICommandPipelineBehavior<TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    private readonly ILogger<LoggingBehavior<TCommand, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TCommand, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TCommand request, CommandHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TCommand).Name;

        _logger.LogInformation("[START] Execution Request {RequestName}", requestName);
        var timer = Stopwatch.StartNew();

        try
        {
            var response = await next();

            timer.Stop();
            _logger.LogInformation("[END] Execution Request {RequestName} Ended in {ElapsedMillisecond}", requestName, timer.ElapsedMilliseconds);

            return response;
        }catch (Exception e)
        {
            timer.Stop();
            _logger.LogError(e, "[ERROR] {RequestName} Failed in {ElapsedMillisecond}", requestName, timer.ElapsedMilliseconds);
            throw;
        }
    }
}