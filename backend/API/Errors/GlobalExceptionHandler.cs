using Core.Exceptions;
using Core.Interfases;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Errors;

// Turns any unhandled exception into a ProblemDetails response and logs it
public sealed class GlobalExceptionHandler : IExceptionHandler
{
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
    {
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),
            BusinessRuleException => (StatusCodes.Status400BadRequest, exception.Message),
            ConflictException => (StatusCodes.Status409Conflict, exception.Message),
            // For example, deleting a record that other records still reference
            DbUpdateException => (StatusCodes.Status409Conflict, "The operation conflicts with related data."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred. Please try again later.")
        };

        var loggingService = httpContext.RequestServices.GetRequiredService<ILoggingService>();
        if (status >= StatusCodes.Status500InternalServerError)
            loggingService.LogError($"{httpContext.Request.Method} {httpContext.Request.Path} failed with status {status}.", exception);
        else
            loggingService.LogInformation($"{httpContext.Request.Method} {httpContext.Request.Path} returned {status}: {title}");

        httpContext.Response.StatusCode = status;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title
            }
        });
    }
}
