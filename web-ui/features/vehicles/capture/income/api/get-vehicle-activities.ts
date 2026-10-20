import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleActivityApiItem } from "@/features/vehicles/capture/income/types/vehicle-activity";

/**
 * Lists activity history for a vehicle owned by the authenticated user.
 */
export function getVehicleActivities(
  vehicleId: string,
): Promise<IVehicleActivityApiItem[]> {
  return apiAgent.get<IVehicleActivityApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/activities`,
  );
}
