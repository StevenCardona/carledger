using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Incomes.UseCases.DeleteIncome;

public sealed class DeleteIncomeUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IRepository<Income> incomeRepository,
    IUnitOfWork unitOfWork,
    IVehicleSummaryCache summaryCache,
    IValidator<DeleteIncomeInput> validator) : IDeleteIncomeUseCase
{
    public async Task<Result<DeleteIncomeOutput>> ExecuteAsync(
        DeleteIncomeInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<DeleteIncomeOutput>.Failure(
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
            return Result<DeleteIncomeOutput>.Failure(profile.Status, profile.Messages);
        }

        var income = await incomeRepository.GetByIdAsync(input.IncomeId, cancellationToken);
        if (income is null)
        {
            return NotFound();
        }

        var ownership = await VehicleOwnershipAccess.FindActiveAsync(
            ownershipReadRepository,
            income.VehicleId,
            profile.Data!.Id,
            cancellationToken);
        if (ownership is null)
        {
            return NotFound();
        }

        incomeRepository.Remove(income);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await summaryCache.InvalidateAsync(income.VehicleId, profile.Data.Id, cancellationToken);

        return Result<DeleteIncomeOutput>.Success(new DeleteIncomeOutput());
    }

    private static Result<DeleteIncomeOutput> NotFound() =>
        Result<DeleteIncomeOutput>.Failure(
            ResultStatus.NotFound,
            new Message("INCOME_NOT_FOUND", "Income was not found."));
}
