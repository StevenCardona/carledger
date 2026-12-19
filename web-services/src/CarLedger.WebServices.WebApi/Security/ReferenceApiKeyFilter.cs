using System.Security.Cryptography;
using System.Text;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Infrastructure.Reference;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;

namespace CarLedger.WebServices.WebApi.Security;

/// <summary>Requires a valid <c>X-Api-Key</c> matching <c>Reference:ApiKey</c> (F1-01).</summary>
public sealed class ReferenceApiKeyFilter(IOptions<ReferenceApiKeyOptions> options) : IAsyncActionFilter
{
    public const string HeaderName = "X-Api-Key";

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var configured = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(configured))
        {
            context.Result = Unauthorized("REFERENCE_API_KEY_NOT_CONFIGURED", "Reference API key is not configured.");
            return;
        }

        if (!context.HttpContext.Request.Headers.TryGetValue(HeaderName, out var provided)
            || string.IsNullOrWhiteSpace(provided))
        {
            context.Result = Unauthorized("UNAUTHORIZED", "X-Api-Key is required.");
            return;
        }

        var expected = Encoding.UTF8.GetBytes(configured.Trim());
        var actual = Encoding.UTF8.GetBytes(provided.ToString().Trim());
        if (expected.Length != actual.Length
            || !CryptographicOperations.FixedTimeEquals(expected, actual))
        {
            context.Result = Unauthorized("UNAUTHORIZED", "X-Api-Key is invalid.");
            return;
        }

        await next();
    }

    private static ObjectResult Unauthorized(string code, string text)
    {
        var response = ApiResponse.From(
            null,
            [new Message(code, text)],
            StatusCodes.Status401Unauthorized);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status401Unauthorized };
    }
}

/// <summary>Marks an action/controller as protected by <see cref="ReferenceApiKeyFilter"/>.</summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class ReferenceApiKeyAttribute : TypeFilterAttribute
{
    public ReferenceApiKeyAttribute()
        : base(typeof(ReferenceApiKeyFilter))
    {
    }
}
