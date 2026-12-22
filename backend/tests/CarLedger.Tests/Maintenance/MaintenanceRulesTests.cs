using System.Text.Json;
using CarLedger.Application.Maintenance.Rules;
using CarLedger.Application.Shared.Alerts;
using CarLedger.Models.Vehicles;
using CarLedger.Tests.Shared;

namespace CarLedger.Tests.Maintenance;

public class MaintenanceRulesTests
{
    private static readonly DateOnly Today = new(2026, 3, 1);

    [Fact]
    public void OilEvery5000_LastAt20000_Now24700_Driving25KmADay_Leaves300KmAbout12Days()
    {
        MaintenanceDueInput input = new(5000, null, Today.AddDays(-150), 20_000, 24_700, 25m, Today, 15, 500);

        MaintenanceDue due = CalculateMaintenanceDue.For(input);

        Assert.Equal(25_000, due.DueKm);
        Assert.Equal(300, due.RemainingKm);
        Assert.Equal(Today.AddDays(12), due.EstimatedDate);
        Assert.Equal(Today.AddDays(12), due.NextDate);
        Assert.Equal(ObligationStatus.DueSoon, due.Status);
    }

    [Fact]
    public void WithoutUsage_OnlyTheKmLeftAreShown()
    {
        MaintenanceDueInput input = new(5000, null, Today.AddDays(-30), 20_000, 21_000, null, Today, 15, 500);

        MaintenanceDue due = CalculateMaintenanceDue.For(input);

        Assert.Equal(4000, due.RemainingKm);
        Assert.Null(due.EstimatedDate);
        Assert.Null(due.NextDate);
        Assert.Equal(ObligationStatus.UpToDate, due.Status);
    }

    [Fact]
    public void KmPerDay_NeedsTwoReadings14DaysApartInTheLast90Days()
    {
        List<KmReading> one = [new(Today.AddDays(-20), 10_000)];
        List<KmReading> tooClose = [new(Today.AddDays(-10), 10_000), new(Today, 10_300)];
        List<KmReading> tooOld = [new(Today.AddDays(-200), 1_000), new(Today.AddDays(-100), 5_000)];
        List<KmReading> enough = [new(Today.AddDays(-100), 1_000), new(Today.AddDays(-30), 23_950), new(Today, 24_700)];

        Assert.Null(CalculateKmPerDay.From(one, Today));
        Assert.Null(CalculateKmPerDay.From(tooClose, Today));
        Assert.Null(CalculateKmPerDay.From(tooOld, Today));
        Assert.Equal(25m, CalculateKmPerDay.From(enough, Today));
    }

    [Fact]
    public void ByMonths_TheEarlierDateCounts_AndAPastDateIsOverdue()
    {
        MaintenanceDueInput byMonths = new(10_000, 6, Today.AddMonths(-5), 20_000, 21_000, 10m, Today, 15, 500);
        MaintenanceDueInput pastDate = new(null, 12, Today.AddMonths(-13), null, 21_000, null, Today, 15, 500);

        MaintenanceDue earlier = CalculateMaintenanceDue.For(byMonths);
        MaintenanceDue overdue = CalculateMaintenanceDue.For(pastDate);

        Assert.Equal(Today.AddMonths(-5).AddMonths(6), earlier.NextDate);
        Assert.Equal(Today.AddDays(900), earlier.EstimatedDate);
        Assert.Equal(ObligationStatus.UpToDate, earlier.Status);
        Assert.Equal(ObligationStatus.Overdue, overdue.Status);
    }

    [Fact]
    public void NoKmLeft_IsOverdue()
    {
        MaintenanceDueInput input = new(5000, null, null, 20_000, 25_200, 25m, Today, 15, 500);

        MaintenanceDue due = CalculateMaintenanceDue.For(input);

        Assert.Equal(-200, due.RemainingKm);
        Assert.Equal(Today, due.EstimatedDate);
        Assert.Equal(ObligationStatus.Overdue, due.Status);
    }

    [Fact]
    public void NothingKnownAboutTheLastOne_CountsFromToday_WithNoData_AndNoIntervalIsNoData()
    {
        MaintenanceDueInput unknown = new(5000, 6, null, null, 30_000, null, Today, 15, 500);
        MaintenanceDueInput noInterval = new(null, null, Today.AddDays(-10), 29_000, 30_000, 25m, Today, 15, 500);

        MaintenanceDue fromToday = CalculateMaintenanceDue.For(unknown);
        MaintenanceDue none = CalculateMaintenanceDue.For(noInterval);

        Assert.Equal(35_000, fromToday.DueKm);
        Assert.Equal(Today.AddMonths(6), fromToday.DueDate);
        Assert.Equal(ObligationStatus.NoData, fromToday.Status);
        Assert.Equal(ObligationStatus.NoData, none.Status);
        Assert.Null(none.DueKm);
    }

    [Fact]
    public void OilChangeAtWorkshopA180000AndB140000_ShowsA40000Difference()
    {
        Guid workshopA = Guid.NewGuid();
        Guid workshopB = Guid.NewGuid();
        List<WorkshopPrice> prices =
        [
            new(workshopA, "Taller A", Today.AddDays(-200), DateTimeOffset.UtcNow, 120_000m),
            new(workshopA, "Taller A", Today.AddDays(-10), DateTimeOffset.UtcNow, 180_000m),
            new(workshopB, "Taller B", Today.AddDays(-60), DateTimeOffset.UtcNow, 140_000m)
        ];

        WorkshopComparison? comparison = CompareWorkshops.For(prices, 0.15m);

        Assert.NotNull(comparison);
        Assert.Equal("Taller A", comparison.ExpensiveWorkshopName);
        Assert.Equal("Taller B", comparison.CheapWorkshopName);
        Assert.Equal(40_000m, comparison.Difference);
    }

    [Fact]
    public void Comparison_UnderTheThresholdOrWithOneWorkshop_IsNotShown()
    {
        Guid workshopA = Guid.NewGuid();
        Guid workshopB = Guid.NewGuid();
        List<WorkshopPrice> close = [new(workshopA, "A", Today, DateTimeOffset.UtcNow, 150_000m), new(workshopB, "B", Today, DateTimeOffset.UtcNow, 140_000m)];
        List<WorkshopPrice> single = [new(workshopA, "A", Today, DateTimeOffset.UtcNow, 150_000m), new(workshopA, "A", Today.AddDays(-5), DateTimeOffset.UtcNow, 90_000m)];

        Assert.Null(CompareWorkshops.For(close, 0.15m));
        Assert.Null(CompareWorkshops.For(single, 0.15m));
    }

    [Fact]
    public void RulesFile_EveryGroupHasItems_AndEveryTypeExistsInTheCatalog()
    {
        MaintenanceRules rules = TestRules.Maintenance;
        HashSet<string> catalogCodes = CatalogCodes();

        foreach (VehicleGroup group in Enum.GetValues<VehicleGroup>())
        {
            Assert.NotEmpty(rules.For(group, ServiceType.Private));
        }

        IEnumerable<string> usedCodes = rules.Groups.SelectMany(group => group.Items).Concat(rules.PublicService).Select(item => item.Type);
        Assert.All(usedCodes, code => Assert.Contains(code, catalogCodes));
        Assert.Contains(rules.For(VehicleGroup.Liviano, ServiceType.Public), item => item.Type == "general_check");
        Assert.DoesNotContain(rules.For(VehicleGroup.Liviano, ServiceType.Private), item => item.Type == "general_check");
    }

    private static HashSet<string> CatalogCodes()
    {
        DirectoryInfo? folder = new(AppContext.BaseDirectory);
        string relative = Path.Combine("src", "CarLedger.Database", "Seeding", "Data", "maintenance-types.json");
        while (folder is not null && !File.Exists(Path.Combine(folder.FullName, relative)))
        {
            folder = folder.Parent;
        }

        string json = File.ReadAllText(Path.Combine(folder!.FullName, relative));
        using JsonDocument document = JsonDocument.Parse(json);
        HashSet<string> codes = document.RootElement.GetProperty("types").EnumerateArray()
            .Select(type => type.GetProperty("code").GetString()!)
            .ToHashSet();

        return codes;
    }
}
