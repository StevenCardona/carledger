using CarLedger.WebServices.Domain.Constants;
using FluentValidation;

namespace CarLedger.WebServices.Application.Movements.UseCases.ListMovements;

public sealed class ListMovementsInputValidator : AbstractValidator<ListMovementsInput>
{
    public ListMovementsInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Type)
            .Must(type => string.IsNullOrWhiteSpace(type) || MovementKinds.IsValidFilter(type))
            .WithErrorCode("TYPE_INVALID")
            .WithMessage("type must be all, expense, fuel, or income.");
        RuleFor(x => x.Limit)
            .InclusiveBetween(1, ListMovementsUseCase.MaxLimit)
            .When(x => x.Limit is not null)
            .WithErrorCode("LIMIT_INVALID")
            .WithMessage("limit must be between 1 and 100.");
        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From!.Value)
            .When(x => x.From is not null && x.To is not null)
            .WithErrorCode("RANGE_INVALID")
            .WithMessage("to must be on or after from.");
    }
}