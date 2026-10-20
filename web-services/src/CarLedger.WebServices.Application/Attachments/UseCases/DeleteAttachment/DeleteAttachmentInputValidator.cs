using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.DeleteAttachment;

public sealed class DeleteAttachmentInputValidator : AbstractValidator<DeleteAttachmentInput>
{
    public DeleteAttachmentInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.AttachmentId).NotEmpty();
    }
}
