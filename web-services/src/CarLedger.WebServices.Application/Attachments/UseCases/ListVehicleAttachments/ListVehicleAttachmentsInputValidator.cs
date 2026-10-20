using FluentValidation;

namespace CarLedger.WebServices.Application.Attachments.UseCases.ListVehicleAttachments;

public sealed class ListVehicleAttachmentsInputValidator : AbstractValidator<ListVehicleAttachmentsInput>
{
    public ListVehicleAttachmentsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.VehicleId).NotEmpty();
    }
}
