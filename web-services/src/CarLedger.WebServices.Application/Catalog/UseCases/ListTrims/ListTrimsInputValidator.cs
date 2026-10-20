using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListTrims;

public sealed class ListTrimsInputValidator : AbstractValidator<ListTrimsInput>
{
    public ListTrimsInputValidator()
    {
        RuleFor(x => x.ModelId)
            .NotEmpty()
            .WithErrorCode("MODEL_ID_REQUIRED")
            .WithMessage("modelId is required.");
    }
}
