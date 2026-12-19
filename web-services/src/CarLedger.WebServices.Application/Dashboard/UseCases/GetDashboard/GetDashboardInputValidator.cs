using CarLedger.WebServices.Application.Dashboard.Engine;
using FluentValidation;

namespace CarLedger.WebServices.Application.Dashboard.UseCases.GetDashboard;

public sealed class GetDashboardInputValidator : AbstractValidator<GetDashboardInput>
{
    public GetDashboardInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Period)
            .Must(period => string.IsNullOrWhiteSpace(period)
                || period.Trim().ToLowerInvariant() is PeriodRange.MonthType or PeriodRange.YearType)
            .WithErrorCode("PERIOD_INVALID")
            .WithMessage("period must be month or year.");
        RuleFor(x => x.Year)
            .InclusiveBetween(1980, 2100)
            .When(x => x.Year is not null)
            .WithErrorCode("YEAR_INVALID")
            .WithMessage("year must be between 1980 and 2100.");
        RuleFor(x => x.Month)
            .InclusiveBetween(1, 12)
            .When(x => x.Month is not null)
            .WithErrorCode("MONTH_INVALID")
            .WithMessage("month must be between 1 and 12.");
    }
}
