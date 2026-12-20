using CarLedger.Application.Vehicles.Rules;
using CarLedger.Models.Vehicles;

namespace CarLedger.Tests.Vehicles;

public class VehicleRulesTests
{
    private static readonly VehicleRules Rules = VehicleRulesLoader.Load(Path.Combine(AppContext.BaseDirectory, "rules", "vehicle-types.json"));

    [Theory]
    [InlineData("AUTOMÓVIL", ServiceType.Private, VehicleType.Car)]
    [InlineData("Automovil", ServiceType.Public, VehicleType.Taxi)]
    [InlineData("MOTOCICLETA", ServiceType.Private, VehicleType.Motorcycle)]
    [InlineData("CAMIONETA", ServiceType.Private, VehicleType.Pickup)]
    [InlineData("campero", ServiceType.Public, VehicleType.Pickup)]
    [InlineData("BUSETA", ServiceType.Public, VehicleType.Minibus)]
    [InlineData("VOLQUETA", ServiceType.Private, VehicleType.DumpTruck)]
    public void FindTypes_GivesTheTypeOfTheCardClassAndService(string vehicleClass, ServiceType service, VehicleType expected)
    {
        List<VehicleTypeRule> types = Rules.FindTypes(vehicleClass, service);

        Assert.Equal(expected, Assert.Single(types).Code);
    }

    [Fact]
    public void FindTypes_ForATruck_OffersBothSizes()
    {
        List<VehicleTypeRule> types = Rules.FindTypes("CAMIÓN", ServiceType.Private);

        Assert.Equal([VehicleType.Truck, VehicleType.DoubleAxleTruck], types.Select(type => type.Code).Order());
    }

    [Theory]
    [InlineData("TRACTOCAMIÓN")]
    [InlineData("REMOLQUE")]
    [InlineData("MAQUINARIA AGRICOLA")]
    [InlineData("CUATRIMOTO")]
    public void IsUnsupportedClass_RefusesTheClassesOutsideV1(string vehicleClass)
    {
        Assert.True(Rules.IsUnsupportedClass(vehicleClass));
        Assert.Empty(Rules.FindTypes(vehicleClass, ServiceType.Private));
    }

    [Fact]
    public void IsUnsupportedClass_AcceptsTheClassesOfV1()
    {
        Assert.False(Rules.IsUnsupportedClass("AUTOMOVIL"));
        Assert.False(Rules.IsUnsupportedClass("MOTOCICLETA"));
        Assert.True(Rules.IsKnownClass("BUS"));
        Assert.False(Rules.IsKnownClass("NAVE ESPACIAL"));
    }

    [Fact]
    public void EveryModality_OnlyListsTypesThatCanHaveItsService()
    {
        foreach (ModalityRule modality in Rules.Modalities)
        {
            foreach (VehicleType type in modality.Types)
            {
                VehicleTypeRule typeRule = Rules.Types.Single(rule => rule.Code == type);
                Assert.Contains(modality.Service, typeRule.Services);
            }
        }
    }

    [Fact]
    public void Loader_RejectsAFileWhereAModalityHasNoRule()
    {
        string brokenPath = Path.Combine(Path.GetTempPath(), "carledger-broken-rules-" + Guid.NewGuid().ToString("N") + ".json");
        string json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "rules", "vehicle-types.json"))
            .Replace("\"code\": \"PublicCargo\"", "\"code\": \"Taxi\"");
        File.WriteAllText(brokenPath, json);

        try
        {
            Assert.Throws<InvalidOperationException>(() => VehicleRulesLoader.Load(brokenPath));
        }
        finally
        {
            File.Delete(brokenPath);
        }
    }
}
