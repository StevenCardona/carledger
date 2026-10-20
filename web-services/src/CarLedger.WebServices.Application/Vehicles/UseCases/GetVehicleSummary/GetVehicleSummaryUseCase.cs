using CarLedger.WebServices.Application.Vehicles.Summary;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Vehicles.UseCases.GetVehicleSummary;

public sealed class GetVehicleSummaryUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IVehiclePeriodSummaryCalculator summaryCalculator,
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

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            input.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return Result<GetVehicleSummaryOutput>.Failure(
                ResultStatus.NotFound,
                new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
        }

        var summary = await summaryCalculator.CalculateAsync(
            input.VehicleId,
            input.From,
            input.To,
            cancellationToken);

        return Result<GetVehicleSummaryOutput>.Success(new GetVehicleSummaryOutput
        {
            Summary = summary
        });
    }
}
