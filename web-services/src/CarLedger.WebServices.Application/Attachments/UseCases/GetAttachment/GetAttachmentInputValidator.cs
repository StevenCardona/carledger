using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachment;

public sealed class GetAttachmentInputValidator : AbstractValidator<GetAttachmentInput>
{
    public GetAttachmentInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.AttachmentId).NotEmpty();
    }
}
