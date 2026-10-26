using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Operations;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.MaintenancePlans.UseCases.CreateMaintenancePlan;

/// <summary>
/// Loads a new version of a reference plan for a class (or a model). Previous versions are kept
/// because pending items may reference their items; readers always use the highest version.
/// </summary>
public sealed class CreateMaintenancePlanUseCase(
    IRepository<MaintenancePlan> planRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateMaintenancePlanInput> validator) : ICreateMaintenancePlanUseCase
{
    private const string DefaultSource = "reference";

    public async Task<Result<CreateMaintenancePlanOutput>> ExecuteAsync(
        CreateMaintenancePlanInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateMaintenancePlanOutput>.Failure(
                ResultStatus.ValidationError,
                ValidationMessages.From(validation));
        }

        var vehicleClass = await classReadRepository.GetByIdAsync(input.VehicleClassId, cancellationToken);
        if (vehicleClass is null)
        {
            return Result<CreateMaintenancePlanOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("VEHICLE_CLASS_NOT_FOUND", "La clase de vehículo no existe."));
        }

        if (input.ModelId is { } modelId)
        {
            var model = await modelReadRepository.GetByIdAsync(modelId, cancellationToken);
            if (model is null)
            {
                return Result<CreateMaintenancePlanOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("MODEL_NOT_FOUND", "El modelo no existe."));
            }
        }

        var classId = input.VehicleClassId;
        var targetModelId = input.ModelId;
        var existing = await planRepository.ListAsync(
            plan => plan.VehicleClassId == classId && plan.ModelId == targetModelId,
            cancellationToken);
        var currentVersion = existing.Count == 0 ? 0 : existing.Max(plan => plan.Version);
        var version = input.Version ?? currentVersion + 1;
        if (version <= currentVersion)
        {
            return Result<CreateMaintenancePlanOutput>.Failure(
                ResultStatus.Conflict,
                new Message(
                    "PLAN_VERSION_NOT_NEWER",
                    $"version must be greater than the current version ({currentVersion})."));
        }

        var plan = new MaintenancePlan
        {
            Id = Guid.NewGuid(),
            VehicleClassId = input.VehicleClassId,
            ModelId = input.ModelId,
            Source = string.IsNullOrWhiteSpace(input.Source) ? DefaultSource : input.Source.Trim(),
            Version = version
        };
        foreach (var item in input.Items)
        {
            plan.Items.Add(new MaintenancePlanItem
            {
                Id = Guid.NewGuid(),
                PlanId = plan.Id,
                ConceptCode = item.ConceptCode.Trim().ToLowerInvariant(),
                Label = item.Label.Trim(),
                IntervalKm = item.IntervalKm,
                IntervalMonths = item.IntervalMonths,
                Notes = string.IsNullOrWhiteSpace(item.Notes) ? null : item.Notes.Trim()
            });
        }

        planRepository.Add(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateMaintenancePlanOutput>.Success(new CreateMaintenancePlanOutput
        {
            PlanId = plan.Id,
            VehicleClassId = plan.VehicleClassId,
            ModelId = plan.ModelId,
            Source = plan.Source,
            Version = plan.Version,
            Items = plan.Items.Select(MaintenancePlanSupport.ToSuggestion).ToArray()
        });
    }
}
