using FluentValidation;

namespace CarLedger.WebServices.Application.Catalog.UseCases.ListModels;

public sealed class ListModelsInputValidator : AbstractValidator<ListModelsInput>
{
    public ListModelsInputValidator()
    {
        RuleFor(x => x.MakeId)
            .NotEmpty()
            .WithErrorCode("MAKE_ID_REQUIRED")
            .WithMessage("makeId is required.");
    }
}
