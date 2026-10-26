import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleMemberApiItem } from "@/features/vehicles/shared/types/vehicle-member";

/**
 * GET /api/v1/vehicles/{id}/members
 */
export function getVehicleMembers(
  vehicleId: string,
): Promise<IVehicleMemberApiItem[]> {
  return apiAgent.get<IVehicleMemberApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/members`,
  );
}
