using System.Text.RegularExpressions;
using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;

public sealed partial class CreateMaintenancePlanInputValidator : AbstractValidator<CreateMaintenancePlanInput>
{
    public const int MaxItems = 50;

    [GeneratedRegex("^[a-z0-9_]+$")]
    private static partial Regex CodePattern();

    public CreateMaintenancePlanInputValidator()
    {
        RuleFor(x => x.VehicleClassId).NotEmpty()
            .WithErrorCode("VEHICLE_CLASS_REQUIRED")
            .WithMessage("vehicleClassId is required.");
        RuleFor(x => x.ModelId).NotEqual(Guid.Empty).When(x => x.ModelId is not null);
        RuleFor(x => x.Source).MaximumLength(40);
        RuleFor(x => x.Version)
            .GreaterThanOrEqualTo(1)
            .When(x => x.Version is not null)
            .WithErrorCode("VERSION_INVALID")
            .WithMessage("version must be at least 1.");
        RuleFor(x => x.Items)
            .NotEmpty()
            .WithErrorCode("ITEMS_REQUIRED")
            .WithMessage("items must have at least one entry.")
            .Must(items => items.Count <= MaxItems)
            .WithErrorCode("ITEMS_TOO_MANY")
            .WithMessage($"items must have at most {MaxItems} entries.");
        RuleFor(x => x.Items)
            .Must(items => items.Select(item => (item.ConceptCode ?? string.Empty).Trim().ToLowerInvariant())
                .Distinct()
                .Count() == items.Count)
            .When(x => x.Items is { Count: > 0 })
            .WithErrorCode("ITEM_DUPLICATED")
            .WithMessage("conceptCode cannot repeat inside a plan.");
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ConceptCode)
                .NotEmpty()
                .MaximumLength(40)
                .Must(code => CodePattern().IsMatch(code.Trim().ToLowerInvariant()))
                .When(i => !string.IsNullOrWhiteSpace(i.ConceptCode))
                .WithErrorCode("CONCEPT_INVALID")
                .WithMessage("conceptCode must use lowercase letters, digits and underscores.");
            item.RuleFor(i => i.ConceptCode)
                .NotEmpty()
                .WithErrorCode("CONCEPT_REQUIRED")
                .WithMessage("conceptCode is required.");
            item.RuleFor(i => i.Label)
                .NotEmpty()
                .WithErrorCode("LABEL_REQUIRED")
                .WithMessage("label is required.")
                .MaximumLength(200);
            item.RuleFor(i => i)
                .Must(i => i.IntervalKm is not null || i.IntervalMonths is not null)
                .WithName("intervalKm")
                .WithErrorCode("INTERVAL_REQUIRED")
                .WithMessage("Each item needs intervalKm or intervalMonths.");
            item.RuleFor(i => i.IntervalKm)
                .InclusiveBetween(1, 1_000_000)
                .When(i => i.IntervalKm is not null)
                .WithErrorCode("INTERVAL_KM_INVALID")
                .WithMessage("intervalKm must be between 1 and 1000000.");
            item.RuleFor(i => i.IntervalMonths)
                .InclusiveBetween(1, 120)
                .When(i => i.IntervalMonths is not null)
                .WithErrorCode("INTERVAL_MONTHS_INVALID")
                .WithMessage("intervalMonths must be between 1 and 120.");
            item.RuleFor(i => i.Notes).MaximumLength(500);
        });
    }
}
