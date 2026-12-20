using System.Security.Claims;
using CarLedger.Application.Profile.UseCases.GetOrCreateCurrentUser;
using CarLedger.Application.Shared.Results;

namespace CarLedger.WebApi.Shared.Auth;

/// <summary>
/// After authentication, turns the Clerk <c>sub</c> of the token into our user id (creating the user on the first
/// request) and leaves it for <c>ApiController.CurrentUserId</c>. It uses its own scope so that a lost
/// insert race never leaves failed changes in the context of the request.
/// </summary>
public class CurrentUserMiddleware(RequestDelegate next)
{
    public const string UserIdItemKey = "CarLedger:CurrentUserId";

    public async Task InvokeAsync(HttpContext httpContext, IServiceScopeFactory scopeFactory)
    {
        string? clerkUserId = httpContext.User.FindFirstValue("sub");
        bool isSignedIn = httpContext.User.Identity?.IsAuthenticated == true && !string.IsNullOrEmpty(clerkUserId);
        if (isSignedIn)
        {
            await using AsyncServiceScope scope = scopeFactory.CreateAsyncScope();
            GetOrCreateCurrentUserUseCase useCase = scope.ServiceProvider.GetRequiredService<GetOrCreateCurrentUserUseCase>();

            Result<Guid> result = await useCase.ExecuteAsync(clerkUserId!, httpContext.RequestAborted);
            httpContext.Items[UserIdItemKey] = result.Value;
        }

        await next(httpContext);
    }
}
