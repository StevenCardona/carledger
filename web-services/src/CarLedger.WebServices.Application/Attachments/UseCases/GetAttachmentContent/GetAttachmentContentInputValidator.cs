using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.GetAttachmentContent;

public sealed class GetAttachmentContentInputValidator : AbstractValidator<GetAttachmentContentInput>
{
    public GetAttachmentContentInputValidator()
    {
        RuleFor(x => x.AttachmentId).NotEmpty();
        RuleFor(x => x.Token).NotEmpty();
    }
}
