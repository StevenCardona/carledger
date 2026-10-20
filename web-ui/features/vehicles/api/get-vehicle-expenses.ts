import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/types/vehicle-expense";

/**
 * Lists expenses for a vehicle owned by the authenticated user.
 */
export function getVehicleExpenses(
  vehicleId: string,
): Promise<IVehicleExpenseApiItem[]> {
  return apiAgent.get<IVehicleExpenseApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/expenses`,
  );
}
