namespace CarLedger.WebServices.Application.Users.UseCases.GetCurrentUser;

/// <summary>Identity claims from the Clerk JWT used for JIT upsert.</summary>
public sealed class GetCurrentUserInput
{
    public required string ClerkUserId { get; init; }

    public string? Email { get; init; }

    public string? DisplayName { get; init; }
}
