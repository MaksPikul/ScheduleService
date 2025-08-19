using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace SchedulingService.Exceptions;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger _logger;
    
    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger
    ) {
        _logger = logger;
    }
    
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception, "Exception occurred: {Message}", exception.Message);

        var problemDetails = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Server error"
        };

        context.Response.StatusCode = problemDetails.Status.Value;

        await context.Response
            .WriteAsJsonAsync(problemDetails, cancellationToken);

        return true;
    }
}