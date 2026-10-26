using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Providers.UseCases.ListProviders;

public sealed class ListProvidersInputValidator : AbstractValidator<ListProvidersInput>
{
    public ListProvidersInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty();
        RuleFor(x => x.Type)
            .Must(type => type is null || ProviderTypes.IsValid(type))
            .WithErrorCode("TYPE_INVALID")
            .WithMessage("type is not valid.");
        RuleFor(x => x.Q).MaximumLength(80);
    }
}
