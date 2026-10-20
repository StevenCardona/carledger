using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public sealed class GetVehicleSummaryInputValidator : AbstractValidator<GetVehicleSummaryInput>
{
    private const int MaxInclusiveDays = 366;

    public GetVehicleSummaryInputValidator()
    {
        RuleFor(x => x.ClerkUserId).NotEmpty().MaximumLength(128);
        RuleFor(x => x.VehicleId).NotEmpty();
        RuleFor(x => x)
            .Must(x => x.From <= x.To)
            .WithErrorCode("INVALID_DATE_RANGE")
            .WithMessage("from must be less than or equal to to.");
        RuleFor(x => x)
            .Must(x => InclusiveDayCount(x.From, x.To) <= MaxInclusiveDays)
            .WithErrorCode("INVALID_DATE_RANGE")
            .WithMessage($"Date range must not exceed {MaxInclusiveDays} inclusive days.");
    }

    private static int InclusiveDayCount(DateOnly from, DateOnly to) =>
        to.DayNumber - from.DayNumber + 1;
}
