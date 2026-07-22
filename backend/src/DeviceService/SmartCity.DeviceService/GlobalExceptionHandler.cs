using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SmartCity.DeviceService.Exceptions;

namespace SmartCity.DeviceService;

/// <summary>
/// Équivalent du GlobalExceptionHandler Java (@RestControllerAdvice) via le mécanisme
/// natif IExceptionHandler introduit dans ASP.NET Core 8, combiné à AddProblemDetails().
/// </summary>
public sealed class GlobalExceptionHandler(IProblemDetailsService problemDetailsService)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext, Exception exception, CancellationToken ct)
    {
        var (status, title) = exception switch
        {
            DeviceNotFoundException => (StatusCodes.Status404NotFound, "Device Not Found"),
            ArgumentException or FormatException => (StatusCodes.Status400BadRequest, "Validation Failed"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error")
        };

        httpContext.Response.StatusCode = status;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            Exception = exception,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = title,
                Detail = status == StatusCodes.Status500InternalServerError
                    ? "An unexpected error occurred"
                    : exception.Message,
                Type = "https://smartcity.dev/errors/" + title.Replace(' ', '-').ToLowerInvariant(),
                Instance = httpContext.Request.Path
            }
        });
    }
}
