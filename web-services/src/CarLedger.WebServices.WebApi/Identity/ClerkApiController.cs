using System.Diagnostics.CodeAnalysis;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.WebApi.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace CarLedger.WebServices.WebApi.Identity;

/// <summary>Shared Clerk identity resolution for authenticated API controllers.</summary>
public abstract class ClerkApiController(IClerkIdentityResolver identityResolver) : ControllerBase
{
    protected bool TryResolveIdentity([NotNullWhen(true)] out ClerkIdentity? identity)
    {
        identity = identityResolver.Resolve(User);
        return identity is not null;
    }

    protected IActionResult UnauthorizedResult() =>
        ResultHttpMapper.ToActionResult(
            Result<object>.Failure(
                ResultStatus.Unauthorized,
                new Message("UNAUTHORIZED", "Authentication is required.")));

    protected static IActionResult CreatedResult(object data)
    {
        var response = ApiResponse.From(data, Array.Empty<Message>(), StatusCodes.Status201Created);
        return new ObjectResult(response) { StatusCode = StatusCodes.Status201Created };
    }
}
