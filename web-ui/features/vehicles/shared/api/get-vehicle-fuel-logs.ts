import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";

/**
 * Lists fuel fill-ups for a vehicle owned by the authenticated user.
 */
export function getVehicleFuelLogs(
  vehicleId: string,
): Promise<IVehicleFuelLogApiItem[]> {
  return apiAgent.get<IVehicleFuelLogApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/fuel-logs`,
  );
}
