import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateVehicleEventBody,
  IVehicleEventApiItem,
} from "@/features/vehicles/shared/types/vehicle-event";

/**
 * POST /api/v1/vehicles/{id}/events
 */
export function createVehicleEvent(
  vehicleId: string,
  body: ICreateVehicleEventBody,
): Promise<IVehicleEventApiItem> {
  return apiAgent.post<IVehicleEventApiItem>(
    `/api/v1/vehicles/${vehicleId}/events`,
    body,
  );
}
