using CarLedger.Application.Movements.Rules;
using CarLedger.Models.Movements;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Movements;

public class MovementRulesTests
{
    [Fact]
    public void KmPerUnit_TwoFullTanks400KmApartWith10GallonsOnTheSecond_Is40()
    {
        FuelLogPoint first = new(Guid.NewGuid(), 10_000, 8m, FuelUnit.Gallon, true);
        FuelLogPoint second = new(Guid.NewGuid(), 10_400, 10m, FuelUnit.Gallon, true);

        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach([second, first]);

        Assert.Equal(40m, kmPerUnit[second.Id]);
        Assert.False(kmPerUnit.ContainsKey(first.Id));
    }

    [Fact]
    public void KmPerUnit_CountsPartialFillsUntilTheNextFullTank()
    {
        FuelLogPoint full = new(Guid.NewGuid(), 1_000, 5m, FuelUnit.Gallon, true);
        FuelLogPoint partial = new(Guid.NewGuid(), 1_200, 4m, FuelUnit.Gallon, false);
        FuelLogPoint nextFull = new(Guid.NewGuid(), 1_500, 6m, FuelUnit.Gallon, true);

        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach([full, partial, nextFull]);

        Assert.Equal(50m, kmPerUnit[nextFull.Id]);
        Assert.False(kmPerUnit.ContainsKey(partial.Id));
    }

    [Fact]
    public void KmPerUnit_DoesNotMixUnits()
    {
        FuelLogPoint gallons = new(Guid.NewGuid(), 1_000, 5m, FuelUnit.Gallon, true);
        FuelLogPoint gas = new(Guid.NewGuid(), 1_300, 10m, FuelUnit.CubicMeter, true);

        Dictionary<Guid, decimal> kmPerUnit = CalculateKmPerUnit.ForEach([gallons, gas]);

        Assert.Empty(kmPerUnit);
    }

    [Theory]
    [InlineData(500_000, 1_000, 500)]
    [InlineData(500_000, 0, null)]
    public void CostPerKm_IsSpentOverKm_AndNoneWithoutKm(int spent, int km, int? expected)
    {
        decimal? costPerKm = CalculateCostPerKm.For(spent, km);

        Assert.Equal(expected, costPerKm is null ? null : (int)costPerKm.Value);
    }

    [Fact]
    public void FuelWarnings_PriceAndEfficiencyOutOfRange_AreBothReported()
    {
        MovementWarningRules rules = TestRules.MovementWarnings;

        List<MovementWarning> warnings = BuildFuelLogWarnings.For(500_000m, 10m, FuelUnit.Gallon, 120m, VehicleGroup.Liviano, rules);

        Assert.Equal(["fuel.price_out_of_range", "fuel.efficiency_out_of_range"], warnings.Select(warning => warning.Code));
    }

    [Fact]
    public void FuelWarnings_NormalGallonsOrOtherUnits_HaveNone()
    {
        MovementWarningRules rules = TestRules.MovementWarnings;

        List<MovementWarning> normal = BuildFuelLogWarnings.For(160_000m, 10m, FuelUnit.Gallon, 120m, VehicleGroup.Moto, rules);
        List<MovementWarning> gas = BuildFuelLogWarnings.For(1_000m, 10m, FuelUnit.CubicMeter, 999m, VehicleGroup.Liviano, rules);

        Assert.Empty(normal);
        Assert.Empty(gas);
    }

    [Fact]
    public void ExpenseWarning_MoreThanTenTimesTheAverage_OnlyWithEnoughHistory()
    {
        MovementWarningRules rules = TestRules.MovementWarnings;

        List<MovementWarning> outlier = BuildExpenseWarnings.For(1_100_000m, [100_000m, 100_000m, 100_000m], rules);
        List<MovementWarning> normal = BuildExpenseWarnings.For(900_000m, [100_000m, 100_000m, 100_000m], rules);
        List<MovementWarning> noHistory = BuildExpenseWarnings.For(9_000_000m, [100_000m], rules);

        Assert.Equal("expense.outlier", Assert.Single(outlier).Code);
        Assert.Empty(normal);
        Assert.Empty(noHistory);
    }

    [Fact]
    public void Loader_AWrongRange_StopsWithTheFileAndTheField()
    {
        string folder = Directory.CreateTempSubdirectory().FullName;
        string path = Path.Combine(folder, "movement-warnings.json");
        string json = File.ReadAllText(Path.Combine(TestRules.Folder, "movement-warnings.json")).Replace("\"min\": 5000", "\"min\": 0");
        File.WriteAllText(path, json);

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => MovementWarningRulesLoader.Load(path));

        Assert.Contains("pricePerGallon", exception.Message);
        Assert.Contains(path, exception.Message);
    }
}
