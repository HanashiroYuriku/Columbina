using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Columbina.Application.Common.Behaviors;

public class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    private readonly ILogger<LoggingBehavior<TRequest, TResponse>> _logger;

    public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> logger)
    {
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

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