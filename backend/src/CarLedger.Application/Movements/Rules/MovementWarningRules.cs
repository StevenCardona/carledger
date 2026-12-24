using CarLedger.Models.Vehicles;

namespace CarLedger.Application.Movements.Rules;

/// <summary>
/// The limits of the soft warnings of fuel logs and expenses, from <c>rules/movement-warnings.json</c>.
/// </summary>
public class MovementWarningRules
{
    public string Source { get; set; } = string.Empty;

    public ValueRange PricePerGallon { get; set; } = new();

    public List<GroupKmPerGallonRange> KmPerGallon { get; set; } = [];

    public OutlierExpenseRule OutlierExpense { get; set; } = new();

    public ValueRange KmPerGallonFor(VehicleGroup group)
    {
        ValueRange range = KmPerGallon.First(candidate => candidate.Group == group);

        return range;
    }
}
