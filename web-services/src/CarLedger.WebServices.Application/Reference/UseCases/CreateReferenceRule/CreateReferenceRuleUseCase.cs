using System.Text.Json;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Geography;
using CarLedger.WebServices.Domain.Entities.Reference;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Reference.UseCases.CreateReferenceRule;

public sealed class CreateReferenceRuleUseCase(
    IRepository<RegulatoryRule> ruleRepository,
    IReadOnlyRepository<City> cityReadRepository,
    IReadOnlyRepository<Department> departmentReadRepository,
    IReadOnlyRepository<VehicleClass> classReadRepository,
    IReadOnlyRepository<VehicleServiceType> serviceTypeReadRepository,
    IUnitOfWork unitOfWork,
    IValidator<CreateReferenceRuleInput> validator) : ICreateReferenceRuleUseCase
{
    public async Task<Result<CreateReferenceRuleOutput>> ExecuteAsync(
        CreateReferenceRuleInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<CreateReferenceRuleOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        if (input.CityId is { } cityId)
        {
            var city = await cityReadRepository.GetByIdAsync(cityId, cancellationToken);
            if (city is null)
            {
                return Result<CreateReferenceRuleOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("CITY_NOT_FOUND", "La ciudad no existe."));
            }
        }

        if (input.DepartmentId is { } departmentId)
        {
            var department = await departmentReadRepository.GetByIdAsync(departmentId, cancellationToken);
            if (department is null)
            {
                return Result<CreateReferenceRuleOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("DEPARTMENT_NOT_FOUND", "El departamento no existe."));
            }
        }

        if (input.VehicleClassId is { } classId)
        {
            var vehicleClass = await classReadRepository.GetByIdAsync(classId, cancellationToken);
            if (vehicleClass is null)
            {
                return Result<CreateReferenceRuleOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("VEHICLE_CLASS_NOT_FOUND", "La clase de vehículo no existe."));
            }
        }

        if (input.ServiceTypeId is { } serviceTypeId)
        {
            var serviceType = await serviceTypeReadRepository.GetByIdAsync(serviceTypeId, cancellationToken);
            if (serviceType is null)
            {
                return Result<CreateReferenceRuleOutput>.Failure(
                    ResultStatus.ValidationError,
                    new Message("SERVICE_TYPE_NOT_FOUND", "El tipo de servicio no existe."));
            }
        }

        var parametersJson = input.Parameters is { } parameters
            ? parameters.GetRawText()
            : "{}";

        var rule = new RegulatoryRule
        {
            Id = Guid.NewGuid(),
            RuleType = input.Type.Trim(),
            CityId = input.CityId,
            DepartmentId = input.DepartmentId,
            VehicleClassId = input.VehicleClassId,
            ServiceTypeId = input.ServiceTypeId,
            ParametersJson = parametersJson,
            ValidFrom = input.ValidFrom,
            ValidTo = input.ValidTo,
            SourceUrl = NormalizeOptional(input.SourceUrl),
            SourceHash = NormalizeOptional(input.SourceHash)
        };

        ruleRepository.Add(rule);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result<CreateReferenceRuleOutput>.Success(
            new CreateReferenceRuleOutput
            {
                Id = rule.Id,
                Type = rule.RuleType,
                Approved = false
            });
    }

    private static string? NormalizeOptional(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
