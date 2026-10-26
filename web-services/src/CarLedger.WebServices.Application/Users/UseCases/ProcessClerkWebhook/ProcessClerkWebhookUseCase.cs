using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Users.UseCases.ProcessClerkWebhook;

public sealed class ProcessClerkWebhookUseCase(
    IDomainUserStore domainUserStore,
    IValidator<ProcessClerkWebhookInput> validator) : IProcessClerkWebhookUseCase
{
    public async Task<Result<ProcessClerkWebhookOutput>> ExecuteAsync(
        ProcessClerkWebhookInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ProcessClerkWebhookOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        switch (input.EventType)
        {
            case "user.created":
                await domainUserStore.EnsureAsync(
                    input.ClerkUserId,
                    input.Email,
                    input.DisplayName,
                    cancellationToken);
                return Result<ProcessClerkWebhookOutput>.Success(
                    new ProcessClerkWebhookOutput { Action = "ensured" });

            case "user.updated":
            {
                var existing = await domainUserStore.FindByClerkUserIdIncludingDeletedAsync(
                    input.ClerkUserId,
                    cancellationToken);
                if (existing is null)
                {
                    await domainUserStore.EnsureAsync(
                        input.ClerkUserId,
                        input.Email,
                        input.DisplayName,
                        cancellationToken);
                    return Result<ProcessClerkWebhookOutput>.Success(
                        new ProcessClerkWebhookOutput { Action = "ensured" });
                }

                if (existing.DeletedAt is not null)
                {
                    return Result<ProcessClerkWebhookOutput>.Success(
                        new ProcessClerkWebhookOutput { Action = "ignored_deleted" });
                }

                await domainUserStore.SyncProfileAsync(
                    input.ClerkUserId,
                    input.Email,
                    input.DisplayName,
                    cancellationToken);
                return Result<ProcessClerkWebhookOutput>.Success(
                    new ProcessClerkWebhookOutput { Action = "updated" });
            }

            case "user.deleted":
                await domainUserStore.SoftDeleteByClerkUserIdAsync(
                    input.ClerkUserId,
                    cancellationToken);
                return Result<ProcessClerkWebhookOutput>.Success(
                    new ProcessClerkWebhookOutput { Action = "soft_deleted" });

            default:
                return Result<ProcessClerkWebhookOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("WEBHOOK_EVENT_UNSUPPORTED", "Evento de Clerk no soportado."));
        }
    }
}
