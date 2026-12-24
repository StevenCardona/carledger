namespace CarLedger.WebApi.Shared.Security;

/// <summary>
/// Everything that protects the API, wired in one place: error handling without details, HTTPS outside development,
/// headers, body size and rate limits. Authentication lives in <c>Shared/Auth</c>.
/// </summary>
public static class ApiSecurity
{
    /// <summary>
    /// Larger than the default 1 MB only for the actions that receive pictures (they set their own limit).
    /// </summary>
    private const long DefaultBodyLimitBytes = 1_048_576;

    public static WebApplicationBuilder AddApiSecurity(this WebApplicationBuilder builder)
    {
        builder.Services.AddProblemDetails();
        builder.Services.AddRateLimiting(builder.Configuration);

        builder.WebHost.ConfigureKestrel(kestrel =>
        {
            kestrel.AddServerHeader = false;
            kestrel.Limits.MaxRequestBodySize = DefaultBodyLimitBytes;
        });

        return builder;
    }

    /// <summary>
    /// The first half of the pipeline, before authentication.
    /// </summary>
    public static WebApplication UseApiSecurityBeforeAuth(this WebApplication app)
    {
        // A request the server refuses (body over the limit → 413) keeps its status instead of becoming a 500.
        ExceptionHandlerOptions exceptionHandlerOptions = new()
        {
            StatusCodeSelector = exception => exception is BadHttpRequestException badRequest ? badRequest.StatusCode : StatusCodes.Status500InternalServerError
        };
        app.UseExceptionHandler(exceptionHandlerOptions);
        app.UseStatusCodePages();

        if (!app.Environment.IsDevelopment())
        {
            app.UseHsts();
            app.UseHttpsRedirection();
        }

        app.UseMiddleware<SecurityHeaders>();

        return app;
    }

    /// <summary>
    /// After authentication, so a request is limited by its user.
    /// </summary>
    public static WebApplication UseApiSecurityAfterAuth(this WebApplication app)
    {
        app.UseRateLimiter();

        return app;
    }
}
