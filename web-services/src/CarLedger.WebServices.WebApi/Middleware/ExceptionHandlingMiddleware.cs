using System.Text.Json;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;

namespace CarLedger.WebServices.WebApi.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (_environment.IsDevelopment())
            {
                _logger.LogError(exception, "Unhandled exception.");
            }
            else
            {
                // Avoid logging EF parameter values / query strings that may include secrets.
                _logger.LogError(
                    "Unhandled exception {ExceptionType}: {Message}",
                    exception.GetType().Name,
                    exception.Message);
            }

            if (context.Response.HasStarted)
            {
                throw;
            }

            context.Response.Clear();
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            context.Response.ContentType = "application/json";

            var payload = ApiResponse.From(
                null,
                [new Message("INTERNAL_ERROR", "An unexpected error occurred.")],
                StatusCodes.Status500InternalServerError);

            await context.Response.WriteAsync(JsonSerializer.Serialize(payload, SerializerOptions));
        }
    }
}
