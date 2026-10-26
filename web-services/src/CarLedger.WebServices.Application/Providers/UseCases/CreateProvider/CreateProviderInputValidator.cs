using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Providers.UseCases.CreateProvider;

public sealed class CreateProviderInputValidator : AbstractValidator<CreateProviderInput>
{
    public CreateProviderInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(ProviderTypes.IsValid)
            .WithErrorCode("TYPE_INVALID")
            .WithMessage("type is not valid.");
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
    }
}
