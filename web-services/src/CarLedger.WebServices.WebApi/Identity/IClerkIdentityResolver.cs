using System.Security.Claims;

namespace CarLedger.WebServices.WebApi.Identity;

/// <summary>Reads Clerk identity claims from an authenticated principal.</summary>
public interface IClerkIdentityResolver
{
    /// <summary>Returns identity when <c>sub</c> / name identifier is present; otherwise null.</summary>
    ClerkIdentity? Resolve(ClaimsPrincipal principal);
}
