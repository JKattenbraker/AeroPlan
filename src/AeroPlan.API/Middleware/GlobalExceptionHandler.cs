using Microsoft.AspNetCore.Diagnostics;
using AeroPlan.Core.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace AeroPlan.API.Middleware
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(
            ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, title, detail) = exception switch
            {
                ValidationException => (
                StatusCodes.Status400BadRequest,
                "Validation Error",
                exception.Message
                ),

                NotFoundException => (
                StatusCodes.Status404NotFound,
                "Not Found",
                exception.Message
                ),

                ConflictException => (
                StatusCodes.Status409Conflict,
                "Conflict",
                exception.Message
                ),

                _ => (
                StatusCodes.Status500InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred."
                )
            };

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = httpContext.Request.Path.Value
            };

            problemDetails.Extensions["traceId"] = httpContext.TraceIdentifier;

            if (statusCode >= 500)
            {

                _logger.LogError(
                    exception,
                    "Unhandled exception occurred while processing request {Method} {Path} with TraceIdentifier {TraceIdentifier}",
                    httpContext.Request.Method,
                    httpContext.Request.Path,
                    httpContext.TraceIdentifier
                );
            }
            else
            {
                _logger.LogWarning(
                    "Request failed with status code {StatusCode}: {Message}. TraceIdentifier: {TraceIdentifier}",
                    statusCode,
                    exception.Message,
                    httpContext.TraceIdentifier
                );
            }

            httpContext.Response.StatusCode = statusCode;
            await httpContext.Response.WriteAsJsonAsync(problemDetails, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
            return true;
        }
    }
}