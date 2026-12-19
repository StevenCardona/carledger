using System.Text;
using CarLedger.WebServices.Application.Movements.Models;
using CarLedger.WebServices.Application.Vehicles;
using CarLedger.WebServices.Common.Results;
using CarLedger.WebServices.Domain.Constants;
using CarLedger.WebServices.Domain.Entities.Catalog;
using CarLedger.WebServices.Domain.Entities.Expenses;
using CarLedger.WebServices.Domain.Entities.Identity;
using CarLedger.WebServices.Domain.Entities.Incomes;
using CarLedger.WebServices.Domain.Entities.Vehicles;
using CarLedger.WebServices.Domain.Ports;
using FluentValidation;

namespace CarLedger.WebServices.Application.Movements.UseCases.ListMovements;

/// <summary>Unified, date-descending feed of expenses, fuel fill-ups and incomes with cursor paging.</summary>
public sealed class ListMovementsUseCase(
    IReadOnlyRepository<User> userReadRepository,
    IReadOnlyRepository<VehicleOwnership> ownershipReadRepository,
    IReadOnlyRepository<Vehicle> vehicleReadRepository,
    IReadOnlyRepository<VehicleTrim> trimReadRepository,
    IReadOnlyRepository<VehicleModel> modelReadRepository,
    IReadOnlyRepository<VehicleMake> makeReadRepository,
    IReadOnlyRepository<Expense> expenseReadRepository,
    IReadOnlyRepository<FuelLog> fuelLogReadRepository,
    IReadOnlyRepository<Income> incomeReadRepository,
    IReadOnlyRepository<ExpenseCategory> categoryReadRepository,
    IValidator<ListMovementsInput> validator) : IListMovementsUseCase
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 100;

    public async Task<Result<ListMovementsOutput>> ExecuteAsync(
        ListMovementsInput input,
        CancellationToken cancellationToken)
    {
        var validation = await validator.ValidateAsync(input, cancellationToken);
        if (!validation.IsValid)
        {
            return Result<ListMovementsOutput>.Failure(
                ResultStatus.ValidationError,
                validation.Errors.Select(error => new Message(
                    string.IsNullOrWhiteSpace(error.ErrorCode) ? "VALIDATION_ERROR" : error.ErrorCode,
                    error.ErrorMessage)));
        }

        string? afterKey = null;
        if (!string.IsNullOrWhiteSpace(input.Cursor) && !TryDecodeCursor(input.Cursor, out afterKey))
        {
            return Result<ListMovementsOutput>.Failure(
                ResultStatus.ValidationError,
                new Message("CURSOR_INVALID", "cursor is not valid."));
        }

        var profile = await DomainProfileGate.RequireCompleteProfileAsync(
            userReadRepository,
            input.ClerkUserId,
            cancellationToken);
        if (!profile.IsSuccess)
        {
            return Result<ListMovementsOutput>.Failure(profile.Status, profile.Messages);
        }

        var ownerships = await VehicleOwnershipAccess.ListActiveForUserAsync(
            ownershipReadRepository,
            profile.Data!.Id,
            cancellationToken);
        var ownedIds = ownerships.Select(ownership => ownership.VehicleId).ToHashSet();
        if (input.VehicleId is { } scopedId)
        {
            if (!ownedIds.Contains(scopedId))
            {
                return Result<ListMovementsOutput>.Failure(
                    ResultStatus.NotFound,
                    new Message("VEHICLE_NOT_FOUND", "Vehicle was not found."));
            }

            ownedIds = [scopedId];
        }

        var vehicles = ownedIds.Count == 0
            ? Array.Empty<Vehicle>()
            : (await vehicleReadRepository.ListAsync(
                vehicle => ownedIds.Contains(vehicle.Id) && vehicle.Status == VehicleStatuses.Active,
                cancellationToken)).ToArray();
        var limit = input.Limit ?? DefaultLimit;
        if (vehicles.Length == 0)
        {
            return Result<ListMovementsOutput>.Success(new ListMovementsOutput { Items = [] });
        }

        var vehicleIds = vehicles.Select(vehicle => vehicle.Id).ToHashSet();
        var names = await VehicleNaming.ResolveManyAsync(
            trimReadRepository,
            modelReadRepository,
            makeReadRepository,
            vehicles,
            cancellationToken);
        var vehiclesById = vehicles.ToDictionary(vehicle => vehicle.Id);
        var from = input.From;
        var to = input.To;
        var type = string.IsNullOrWhiteSpace(input.Type)
            ? MovementKinds.All
            : input.Type.Trim().ToLowerInvariant();

        var rows = new List<(string Key, MovementItem Item)>();

        if (type is MovementKinds.All or MovementKinds.Expense or MovementKinds.Fuel)
        {
            var categories = await categoryReadRepository.ListAsync(cancellationToken: cancellationToken);
            var categoryCodes = categories.ToDictionary(
                category => category.Id,
                category => ExpenseCategoryCodes.NormalizeLegacy(category.Code));
            var expenses = await expenseReadRepository.ListAsync(
                expense => vehicleIds.Contains(expense.VehicleId)
                    && (from == null || expense.EventDate >= from)
                    && (to == null || expense.EventDate <= to),
                cancellationToken);
            var expenseIds = expenses.Select(expense => expense.Id).ToHashSet();
            var fuelLogs = expenseIds.Count == 0
                ? Array.Empty<FuelLog>()
                : (await fuelLogReadRepository.ListAsync(
                    log => expenseIds.Contains(log.ExpenseId),
                    cancellationToken)).ToArray();
            var logByExpense = fuelLogs.ToDictionary(log => log.ExpenseId);

            foreach (var expense in expenses)
            {
                var categoryCode = categoryCodes.GetValueOrDefault(expense.CategoryId, ExpenseCategoryCodes.Other);
                var isFuel = categoryCode == ExpenseCategoryCodes.Fuel || logByExpense.ContainsKey(expense.Id);
                var kind = isFuel ? MovementKinds.Fuel : MovementKinds.Expense;
                if (type != MovementKinds.All && type != kind)
                {
                    continue;
                }

                // Fuel rows are addressed by the fuel log so the client can open PUT /fuel-logs/{id}.
                var id = logByExpense.TryGetValue(expense.Id, out var log) ? log.Id : expense.Id;
                rows.Add(Row(
                    vehiclesById[expense.VehicleId],
                    names,
                    id,
                    kind,
                    expense.EventDate,
                    isFuel ? "Tanqueo" : ExpenseTitle(expense, categoryCode),
                    isFuel ? null : expense.ConceptCode,
                    categoryCode,
                    expense.Amount.Amount,
                    -expense.Amount.Amount,
                    expense.Odometer,
                    expense.AttachmentId is not null,
                    isFuel ? expense.Id : null));
            }
        }

        if (type is MovementKinds.All or MovementKinds.Income)
        {
            var incomes = await incomeReadRepository.ListAsync(
                income => vehicleIds.Contains(income.VehicleId)
                    && (from == null || income.EventDate >= from)
                    && (to == null || income.EventDate <= to),
                cancellationToken);
            foreach (var income in incomes)
            {
                rows.Add(Row(
                    vehiclesById[income.VehicleId],
                    names,
                    income.Id,
                    MovementKinds.Income,
                    income.EventDate,
                    string.IsNullOrWhiteSpace(income.Description) ? "Ingreso" : income.Description.Trim(),
                    null,
                    null,
                    income.Amount.Amount,
                    income.Amount.Amount,
                    income.Odometer,
                    false,
                    null));
            }
        }

        var ordered = rows
            .OrderByDescending(row => row.Key, StringComparer.Ordinal)
            .Where(row => afterKey is null || string.CompareOrdinal(row.Key, afterKey) < 0)
            .Take(limit + 1)
            .ToArray();

        var page = ordered.Take(limit).ToArray();
        var nextCursor = ordered.Length > limit ? EncodeCursor(page[^1].Key) : null;

        return Result<ListMovementsOutput>.Success(new ListMovementsOutput
        {
            Items = page.Select(row => row.Item).ToArray(),
            NextCursor = nextCursor
        });
    }

    private static (string Key, MovementItem Item) Row(
        Vehicle vehicle,
        IReadOnlyDictionary<Guid, VehicleNaming.CatalogNames> names,
        Guid id,
        string kind,
        DateOnly date,
        string title,
        string? conceptCode,
        string? categoryCode,
        decimal amount,
        decimal signedAmount,
        int? odometer,
        bool hasAttachment,
        Guid? expenseId)
    {
        var vehicleNames = names.TryGetValue(vehicle.Id, out var found) ? found : VehicleNaming.CatalogNames.Empty;
        var key = $"{date:yyyyMMdd}|{kind}|{id:N}";
        return (key, new MovementItem
        {
            Id = id,
            Kind = kind,
            Date = date,
            Title = title,
            ConceptCode = conceptCode,
            CategoryCode = categoryCode,
            Amount = amount,
            SignedAmount = signedAmount,
            OdometerKm = odometer is > 0 ? odometer : null,
            VehicleId = vehicle.Id,
            VehicleName = VehicleNaming.BuildDisplayName(vehicleNames, vehicle.Plate),
            Plate = vehicle.Plate,
            HasAttachment = hasAttachment,
            ExpenseId = expenseId
        });
    }

    private static string ExpenseTitle(Expense expense, string categoryCode)
    {
        var description = string.IsNullOrWhiteSpace(expense.Description) ? null : expense.Description.Trim();
        var concept = ExpenseConceptCodes.Find(expense.ConceptCode);
        if (concept is null)
        {
            return description ?? ExpenseCategoryCodes.Label(categoryCode);
        }

        return concept.Code == ExpenseConceptCodes.Other && description is not null ? description : concept.Label;
    }

    private static string EncodeCursor(string key) =>
        Convert.ToBase64String(Encoding.UTF8.GetBytes(key)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

    private static bool TryDecodeCursor(string cursor, out string key)
    {
        key = string.Empty;
        try
        {
            var padded = cursor.Replace('-', '+').Replace('_', '/');
            padded = padded.PadRight(padded.Length + (4 - padded.Length % 4) % 4, '=');
            key = Encoding.UTF8.GetString(Convert.FromBase64String(padded));
            return key.Length > 0 && key.Count(c => c == '|') == 2;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}