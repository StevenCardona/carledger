using CarLedger.WebServices.Application.Caching;
using CarLedger.WebServices.Application.Vehicles.Access;
using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

/// <summary>Period summary plus the vehicle health indicator (design B-10).</summary>
public sealed class GetVehicleSummaryUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IVehicleAccessService vehicleAccessService,
    IVehiclePeriodSummaryCalculator summaryCalculator,
    IVehicleHealthCalculator healthCalculator,
    ICachePort cache,
    IValidator<GetVehicleSummaryInput> validator) : IGetVehicleSummaryUseCase
{
    public async Task<Result<GetVehicleSummaryOutput>> ExecuteAsync(
        GetVehicleSummaryInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<GetVehicleSummaryOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<GetVehicleSummaryOutput>.Failure(profile.Status, profile.Messages);
        }

        var denial = await VehicleAccessGuard.DenyAsync(
            vehicleAccessService,
            input.VehicleId,
            profile.Data!.Id,
            VehicleAccessActions.View,
            cancellationToken);
        if (denial is not null)
        {
            return Result<GetVehicleSummaryOutput>.Failure(denial.Status, denial.Message);
        }

        var periodKey = $"{input.From:yyyy-MM-dd}_{input.To:yyyy-MM-dd}";
        var cacheKey = CacheKeys.Summary(input.VehicleId, periodKey);
        var cached = await cache.GetAsync<GetVehicleSummaryOutput>(cacheKey, cancellationToken);
        if (cached is not null)
        {
            return Result<GetVehicleSummaryOutput>.Success(cached);
        }

        var summary = await summaryCalculator.CalculateAsync(
            input.VehicleId,
            input.From,
            input.To,
            cancellationToken);
        summary.Health = await healthCalculator.CalculateAsync(
            input.VehicleId,
            ColombiaCalendar.Today(),
            cancellationToken);

        var output = new GetVehicleSummaryOutput
        {
            Summary = summary,
            Health = summary.Health
        };
        await cache.SetAsync(cacheKey, output, CacheKeys.SummaryTtl, cancellationToken);
        return Result<GetVehicleSummaryOutput>.Success(output);
    }
}
