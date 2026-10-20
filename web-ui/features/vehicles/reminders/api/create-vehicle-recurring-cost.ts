import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateRecurringCostBody,
  IVehicleRecurringCostApiItem,
} from "@/features/vehicles/reminders/types/vehicle-recurring-cost";

/**
 * Creates a recurring cost for a vehicle owned by the authenticated user.
 */
export function createVehicleRecurringCost(
  vehicleId: string,
  body: ICreateRecurringCostBody,
): Promise<IVehicleRecurringCostApiItem> {
  return apiAgent.post<IVehicleRecurringCostApiItem>(
    `/api/v1/vehicles/${vehicleId}/recurring-costs`,
    body,
  );
}
