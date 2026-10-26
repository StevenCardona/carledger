namespace CarLedger.WebServices.Application.Users.UseCases.ProcessClerkWebhook;

public sealed class ProcessClerkWebhookInput
{
    public required string EventType { get; init; }

    public required string ClerkUserId { get; init; }

    public string? Email { get; init; }

    public string? DisplayName { get; init; }
}
