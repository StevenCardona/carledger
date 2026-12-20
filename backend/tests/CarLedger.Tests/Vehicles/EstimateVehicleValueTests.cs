using CarLedger.Application.Vehicles.Rules;

namespace CarLedger.Tests.Vehicles;

public class EstimateVehicleValueTests
{
    private static readonly DateOnly Today = new(2026, 12, 20);

    [Fact]
    public void Estimate_ThreeYearsAfterBuyingAtSixtyMillion_IsFortyTwoMillion()
    {
        DepreciationRules rules = new();

        decimal? value = EstimateVehicleValue.Estimate(60_000_000m, new DateOnly(2023, 12, 20), Today, rules);

        Assert.Equal(42_000_000m, value);
    }

    [Theory]
    [InlineData(null, "2023-01-01")]
    [InlineData(60_000_000, null)]
    [InlineData(null, null)]
    public void Estimate_WithoutPriceOrDate_IsNull(int? price, string? date)
    {
        DateOnly? purchaseDate = date is null ? null : DateOnly.Parse(date);

        decimal? value = EstimateVehicleValue.Estimate(price, purchaseDate, Today, new DepreciationRules());

        Assert.Null(value);
    }

    [Fact]
    public void Estimate_CountsOnlyWholeMonths()
    {
        decimal? value = EstimateVehicleValue.Estimate(120_000_000m, new DateOnly(2026, 6, 21), Today, new DepreciationRules());

        // Five whole months (the sixth is not complete until June 21 → Dec 21): 10 % a year → 5/12 of 12M lost.
        Assert.Equal(115_000_000m, value);
    }

    [Fact]
    public void Estimate_NeverGoesBelowTheResidual()
    {
        DepreciationRules rules = new() { ResidualPercent = 20m };

        decimal? value = EstimateVehicleValue.Estimate(50_000_000m, new DateOnly(2000, 1, 1), Today, rules);

        Assert.Equal(10_000_000m, value);
    }

    [Fact]
    public void Estimate_ForAFuturePurchaseDate_IsThePrice()
    {
        decimal? value = EstimateVehicleValue.Estimate(50_000_000m, new DateOnly(2027, 3, 1), Today, new DepreciationRules());

        Assert.Equal(50_000_000m, value);
    }

    [Fact]
    public void Estimate_FollowsTheRateOfTheRules()
    {
        DepreciationRules rules = new() { AnnualRatePercent = 20m };

        decimal? value = EstimateVehicleValue.Estimate(60_000_000m, new DateOnly(2024, 12, 20), Today, rules);

        Assert.Equal(36_000_000m, value);
    }

    [Fact]
    public void Load_TheShippedFile_HasTheTenPercentStraightLineDefault()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "rules", "depreciation.json");

        DepreciationRules rules = DepreciationRulesLoader.Load(path);

        Assert.Equal("StraightLine", rules.Method);
        Assert.Equal(10m, rules.AnnualRatePercent);
        Assert.Equal(0m, rules.ResidualPercent);
    }

    [Theory]
    [InlineData("""{ "method": "StraightLine", "annualRatePercent": 0, "residualPercent": 0 }""")]
    [InlineData("""{ "method": "StraightLine", "annualRatePercent": 10, "residualPercent": 100 }""")]
    [InlineData("""{ "method": "Declining", "annualRatePercent": 10, "residualPercent": 0 }""")]
    public void Load_AWrongFile_StopsWithAMessage(string json)
    {
        string path = Path.Combine(Path.GetTempPath(), "depreciation-" + Guid.NewGuid().ToString("N") + ".json");
        File.WriteAllText(path, json);

        try
        {
            Assert.Throws<InvalidOperationException>(() => DepreciationRulesLoader.Load(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
