using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CarLedger.WebApi.Shared.Security;

/// <summary>
/// Request limits per user (or per address when nobody is signed in). A request over the limit gets a 429 problem
/// with <c>request.rate_limited</c> and a <c>Retry-After</c> header.
/// </summary>
public static class RateLimiting
{
    public const string AiPolicy = "ai";
    public const string UploadsPolicy = "uploads";

    public static IServiceCollection AddRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        RateLimitSettings settings = configuration.GetSection(RateLimitSettings.SectionName).Get<RateLimitSettings>()
            ?? new RateLimitSettings();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(AiPolicy, httpContext => CreatePartition(httpContext, settings.Ai));
            options.AddPolicy(UploadsPolicy, httpContext => CreatePartition(httpContext, settings.Uploads));
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext => CreateWritesPartition(httpContext, settings.Writes));
            options.OnRejected = WriteRejectionAsync;
        });

        return services;
    }

    /// <summary>
    /// The writes limit: reads are not limited here.
    /// </summary>
    private static RateLimitPartition<string> CreateWritesPartition(HttpContext httpContext, RateLimitPolicySettings policy)
    {
        bool isWrite = HttpMethods.IsPost(httpContext.Request.Method)
            || HttpMethods.IsPut(httpContext.Request.Method)
            || HttpMethods.IsDelete(httpContext.Request.Method);
        if (!isWrite)
        {
            return RateLimitPartition.GetNoLimiter("reads");
        }

        RateLimitPartition<string> partition = CreatePartition(httpContext, policy);

        return partition;
    }

    private static RateLimitPartition<string> CreatePartition(HttpContext httpContext, RateLimitPolicySettings policy)
    {
        string? userId = httpContext.User.FindFirstValue("sub");
        string? address = httpContext.Connection.RemoteIpAddress?.ToString();
        string partitionKey = userId ?? address ?? "unknown";

        RateLimitPartition<string> partition = RateLimitPartition.GetFixedWindowLimiter(partitionKey, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = policy.PermitLimit,
            Window = TimeSpan.FromSeconds(policy.WindowSeconds),
            QueueLimit = 0
        });

        return partition;
    }

    private static async ValueTask WriteRejectionAsync(OnRejectedContext rejection, CancellationToken cancellationToken)
    {
        HttpContext httpContext = rejection.HttpContext;

        bool hasRetryAfter = rejection.Lease.TryGetMetadata(MetadataName.RetryAfter, out TimeSpan retryAfter);
        if (hasRetryAfter)
        {
            httpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }

        ProblemDetails problem = new()
        {
            Status = StatusCodes.Status429TooManyRequests,
            Title = "request.rate_limited",
            Detail = "Hiciste muchas solicitudes seguidas. Espera un momento e inténtalo de nuevo."
        };
        problem.Extensions["code"] = "request.rate_limited";

        httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
    }
}
