using System.Diagnostics;
using Cortex.Mediator.Commands;
using Microsoft.Extensions.Logging;

namespace Columbina.Application.Common.Behaviors;

public class CommandLoggingBehavior<TCommand, TResponse> : ICommandPipelineBehavior<TCommand, TResponse> where TCommand : ICommand<TResponse>
{
    private readonly ILogger<CommandLoggingBehavior<TCommand, TResponse>> _logger;

    public CommandLoggingBehavior(ILogger<CommandLoggingBehavior<TCommand, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TCommand request, CommandHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TCommand).Name;

        _logger.LogInformation($"[START] Execution Request {requestName}");
        var timer = Stopwatch.StartNew();

        try
        {
            var response = await next();

            timer.Stop();
            _logger.LogInformation($"[END] Execution Request {requestName} Ended in {timer.ElapsedMilliseconds} ms");

            return response;
        }catch (Exception e)
        {
            timer.Stop();
            _logger.LogError(e, $"[ERROR] {requestName} Failed in {timer.ElapsedMilliseconds} ms");
            throw;
        }
    }
}