namespace CarLedger.WebApi.Shared.Security;

/// <summary>
/// Adds the protective headers to every response. Swagger is left out of the content policy so its page can load.
/// </summary>
public class SecurityHeaders(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext httpContext)
    {
        httpContext.Response.OnStarting(() =>
        {
            IHeaderDictionary headers = httpContext.Response.Headers;
            headers.XContentTypeOptions = "nosniff";
            headers.XFrameOptions = "DENY";
            headers["Referrer-Policy"] = "no-referrer";

            bool isSwagger = httpContext.Request.Path.StartsWithSegments("/swagger");
            if (!isSwagger)
            {
                headers.ContentSecurityPolicy = "default-src 'none'; frame-ancestors 'none'";
            }

            return Task.CompletedTask;
        });

        await next(httpContext);
    }
}
