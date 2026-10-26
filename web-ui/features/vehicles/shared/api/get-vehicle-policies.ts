import { apiAgent } from "@/lib/api/api-agent";
import type { IVehiclePolicyApiItem } from "@/features/vehicles/shared/types/vehicle-policy";

/**
 * GET /api/v1/vehicles/{id}/policies
 */
export function getVehiclePolicies(
  vehicleId: string,
): Promise<IVehiclePolicyApiItem[]> {
  return apiAgent.get<IVehiclePolicyApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/policies`,
  );
}
