using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.ProcessClerkWebhook;

public sealed class ProcessClerkWebhookInputValidator : AbstractValidator<ProcessClerkWebhookInput>
{
    private static readonly HashSet<string> Supported = new(StringComparer.Ordinal)
    {
        "user.created",
        "user.updated",
        "user.deleted"
    };

    public ProcessClerkWebhookInputValidator()
    {
        RuleFor(x => x.EventType)
            .Must(type => Supported.Contains(type))
            .WithErrorCode("WEBHOOK_EVENT_UNSUPPORTED")
            .WithMessage("Evento de Clerk no soportado.");

        RuleFor(x => x.ClerkUserId)
            .NotEmpty()
            .MaximumLength(128)
            .WithErrorCode("CLERK_USER_ID_REQUIRED")
            .WithMessage("data.id de Clerk es obligatorio.");
    }
}
