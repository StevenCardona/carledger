using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.CreateAttachment;

public sealed class CreateAttachmentInputValidator : AbstractValidator<CreateAttachmentInput>
{
    public CreateAttachmentInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(AttachmentTypes.IsValid)
            .WithErrorCode("ATTACHMENT_TYPE_INVALID")
            .WithMessage("Attachment type must be invoice or document.");
        RuleFor(x => x.ContentType)
            .NotEmpty()
            .Must(AttachmentContentTypes.IsAllowed)
            .WithErrorCode("CONTENT_TYPE_INVALID")
            .WithMessage("Content type must be image/jpeg, image/png, image/webp, or application/pdf.");
        RuleFor(x => x.SizeBytes)
            .GreaterThan(0)
            .WithErrorCode("FILE_EMPTY")
            .WithMessage("File is empty.")
            .LessThanOrEqualTo(AttachmentContentTypes.MaxSizeBytes)
            .WithErrorCode("FILE_TOO_LARGE")
            .WithMessage("File exceeds the 5 MB limit.");
        RuleFor(x => x.Content).NotNull();
    }
}
