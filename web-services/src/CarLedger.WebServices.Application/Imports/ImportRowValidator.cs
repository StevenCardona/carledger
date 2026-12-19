using CarLedger.WebServices.Application.FuelLogs;
using CarLedger.WebServices.Domain.Constants;

namespace CarLedger.WebServices.Application.Imports;

/// <summary>Validated (or rejected) view of one import record (design B-11).</summary>
internal sealed record ImportRowDraft(
    int RowNumber,
    DateOnly? Date,
    string? RowType,
    string? ConceptCode,
    decimal? Amount,
    int? OdometerKm,
    decimal? Gallons,
    string? Description,
    string? ProviderName,
    string? Error)
{
    public bool IsValid => Error is null;
}

/// <summary>Per-row validation with Spanish messages. Columns: fecha,tipo,concepto,valor,km,galones,descripcion,proveedor.</summary>
internal static class ImportRowValidator
{
    public const string DateColumn = "fecha";
    public const string TypeColumn = "tipo";
    public const string ConceptColumn = "concepto";
    public const string AmountColumn = "valor";
    public const string OdometerColumn = "km";
    public const string GallonsColumn = "galones";
    public const string DescriptionColumn = "descripcion";
    public const string ProviderColumn = "proveedor";

    public const decimal MaxAmount = 999_999_999m;
    public const int MaxOdometer = 10_000_000;
    public const int DescriptionMaxLength = 500;
    public const int ProviderMaxLength = 200;

    public static readonly IReadOnlyList<string> RequiredColumns = [DateColumn, TypeColumn, AmountColumn];

    public static readonly IReadOnlyList<string> AllColumns =
    [
        DateColumn, TypeColumn, ConceptColumn, AmountColumn,
        OdometerColumn, GallonsColumn, DescriptionColumn, ProviderColumn
    ];

    private static readonly IReadOnlyDictionary<string, string> ConceptLookup = BuildConceptLookup();

    public static ImportRowDraft Validate(ImportCsvRecord record, DateOnly today)
    {
        var errors = new List<string>();

        DateOnly? date = null;
        var rawDate = record.Get(DateColumn);
        if (rawDate is null)
        {
            errors.Add("Falta la fecha.");
        }
        else if (!ImportText.TryParseDate(rawDate, out var parsedDate))
        {
            errors.Add("La fecha no es válida (usa AAAA-MM-DD o DD/MM/AAAA).");
        }
        else if (parsedDate > today)
        {
            errors.Add("La fecha no puede ser futura.");
        }
        else
        {
            date = parsedDate;
        }

        string? rowType = null;
        var rawType = record.Get(TypeColumn);
        if (rawType is null)
        {
            errors.Add("Falta el tipo (gasto, tanqueo o ingreso).");
        }
        else
        {
            var normalizedType = ImportText.Normalize(rawType);
            if (ImportRowTypes.IsValid(normalizedType))
            {
                rowType = ImportRowTypes.Normalize(normalizedType);
            }
            else
            {
                errors.Add("El tipo debe ser gasto, tanqueo o ingreso.");
            }
        }

        decimal? amount = null;
        var rawAmount = record.Get(AmountColumn);
        if (rawAmount is null)
        {
            errors.Add("Falta el valor.");
        }
        else if (!ImportText.TryParseMoney(rawAmount, out var parsedAmount) || parsedAmount <= 0)
        {
            errors.Add("El valor debe ser un número mayor que 0.");
        }
        else if (parsedAmount > MaxAmount)
        {
            errors.Add("El valor es demasiado alto.");
        }
        else
        {
            amount = Math.Round(parsedAmount, 2, MidpointRounding.AwayFromZero);
        }

        int? odometer = null;
        var rawOdometer = record.Get(OdometerColumn);
        if (rawOdometer is not null)
        {
            if (!ImportText.TryParseInt(rawOdometer, out var parsedOdometer)
                || parsedOdometer < 0
                || parsedOdometer > MaxOdometer)
            {
                errors.Add("El kilometraje no es válido.");
            }
            else
            {
                odometer = parsedOdometer;
            }
        }
        else if (rowType is ImportRowTypes.Expense or ImportRowTypes.Fuel)
        {
            errors.Add("Falta el kilometraje.");
        }

        decimal? gallons = null;
        var rawGallons = record.Get(GallonsColumn);
        if (rawGallons is not null)
        {
            if (!ImportText.TryParseDecimal(rawGallons, out var parsedGallons)
                || parsedGallons < FuelLogCalculator.MinGallons
                || parsedGallons > FuelLogCalculator.MaxGallons)
            {
                errors.Add("Los galones deben estar entre 0,1 y 300.");
            }
            else
            {
                gallons = Math.Round(parsedGallons, 3, MidpointRounding.AwayFromZero);
            }
        }
        else if (rowType == ImportRowTypes.Fuel)
        {
            errors.Add("Faltan los galones del tanqueo.");
        }

        string? conceptCode = null;
        var rawConcept = record.Get(ConceptColumn);
        if (rowType == ImportRowTypes.Expense)
        {
            if (rawConcept is null)
            {
                errors.Add("Falta el concepto del gasto.");
            }
            else if (ExpenseConceptCodes.IsFuel(ImportText.Normalize(rawConcept)))
            {
                errors.Add("El combustible va con el tipo tanqueo.");
            }
            else if (ConceptLookup.TryGetValue(ImportText.Normalize(rawConcept), out var code))
            {
                conceptCode = code;
            }
            else
            {
                errors.Add("El concepto no es válido (cambio de aceite, mantenimiento, SOAT, tecnomecánica, impuesto, seguro u otro).");
            }
        }

        var description = record.Get(DescriptionColumn);
        if (rowType == ImportRowTypes.Income && description is null)
        {
            description = rawConcept;
        }

        if (description is { Length: > DescriptionMaxLength })
        {
            errors.Add($"La descripción supera {DescriptionMaxLength} caracteres.");
        }

        var provider = record.Get(ProviderColumn);
        if (provider is { Length: > ProviderMaxLength })
        {
            errors.Add($"El proveedor supera {ProviderMaxLength} caracteres.");
        }

        var error = errors.Count == 0 ? null : string.Join(" ", errors);
        if (error is { Length: > 500 })
        {
            error = error[..500];
        }

        return new ImportRowDraft(
            record.Number,
            date,
            rowType,
            conceptCode,
            amount,
            odometer,
            gallons,
            description,
            provider,
            error);
    }

    private static Dictionary<string, string> BuildConceptLookup()
    {
        var lookup = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var definition in ExpenseConceptCodes.All)
        {
            lookup[definition.Code] = definition.Code;
            lookup[ImportText.Normalize(definition.Label)] = definition.Code;
        }

        lookup["aceite"] = ExpenseConceptCodes.OilChange;
        lookup["mantenimiento"] = ExpenseConceptCodes.MaintenanceGeneral;
        lookup["reparacion"] = ExpenseConceptCodes.MaintenanceGeneral;
        lookup["taller"] = ExpenseConceptCodes.MaintenanceGeneral;
        lookup["tecno"] = ExpenseConceptCodes.Tecnomecanica;
        lookup["impuesto"] = ExpenseConceptCodes.VehicleTax;
        lookup["seguro todo riesgo"] = ExpenseConceptCodes.Insurance;
        lookup["otro"] = ExpenseConceptCodes.Other;
        return lookup;
    }
}
