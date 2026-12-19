import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleEventApiItem } from "@/features/vehicles/shared/types/vehicle-event";

/**
 * GET /api/v1/vehicles/{id}/events
 */
export function getVehicleEvents(
  vehicleId: string,
): Promise<IVehicleEventApiItem[]> {
  return apiAgent.get<IVehicleEventApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/events`,
  );
}
