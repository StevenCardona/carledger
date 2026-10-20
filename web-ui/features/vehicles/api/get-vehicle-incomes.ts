import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/types/vehicle-income";

/**
 * Lists incomes for a vehicle owned by the authenticated user.
 */
export function getVehicleIncomes(
  vehicleId: string,
): Promise<IVehicleIncomeApiItem[]> {
  return apiAgent.get<IVehicleIncomeApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/incomes`,
  );
}
