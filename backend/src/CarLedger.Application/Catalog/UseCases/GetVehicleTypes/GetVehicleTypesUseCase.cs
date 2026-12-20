using CarLedger.Application.Vehicles.Rules;

namespace CarLedger.Application.Catalog.UseCases.GetVehicleTypes;

public class GetVehicleTypesUseCase(VehicleRules rules)
{
    public VehicleTypesOutput Execute()
    {
        VehicleTypesOutput output = new(rules.Types, rules.Modalities);

        return output;
    }
}
