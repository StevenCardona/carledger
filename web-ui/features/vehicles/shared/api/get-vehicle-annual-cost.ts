import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleAnnualCostApi } from "@/features/vehicles/shared/types/vehicle-annual-cost";

/**
 * GET /api/v1/vehicles/{id}/annual-cost
 */
export function getVehicleAnnualCost(
  vehicleId: string,
): Promise<IVehicleAnnualCostApi> {
  return apiAgent.get<IVehicleAnnualCostApi>(
    `/api/v1/vehicles/${vehicleId}/annual-cost`,
  );
}
