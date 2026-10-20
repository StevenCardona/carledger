import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleApiDetail } from "@/features/vehicles/shared/types/vehicle-detail";

/**
 * Loads a single vehicle owned by the authenticated user.
 */
export function getVehicle(id: string): Promise<IVehicleApiDetail> {
  return apiAgent.get<IVehicleApiDetail>(`/api/v1/vehicles/${id}`);
}
