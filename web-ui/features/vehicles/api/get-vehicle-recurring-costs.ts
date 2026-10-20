import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleRecurringCostApiItem } from "@/features/vehicles/types/vehicle-recurring-cost";

/**
 * Lists recurring costs for a vehicle owned by the authenticated user.
 */
export function getVehicleRecurringCosts(
  vehicleId: string,
): Promise<IVehicleRecurringCostApiItem[]> {
  return apiAgent.get<IVehicleRecurringCostApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/recurring-costs`,
  );
}
