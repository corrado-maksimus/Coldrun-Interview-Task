using System.Text.Json;
using ERP.Modules.Trucks.Domain.Exceptions;
using ERP.SharedKernel.Exceptions;

namespace ERP.API.Middleware;

public sealed class ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            NotFoundException e                  => (StatusCodes.Status404NotFound, e.Message),
            ConflictException e                  => (StatusCodes.Status409Conflict, e.Message),
            InvalidStatusTransitionException e   => (StatusCodes.Status422UnprocessableEntity, e.Message),
            _                                    => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;

        var body = JsonSerializer.Serialize(new { error = message });
        return context.Response.WriteAsync(body);
    }
}
