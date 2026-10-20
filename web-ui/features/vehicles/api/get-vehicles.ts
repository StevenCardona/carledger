import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleApiListItem } from "@/features/vehicles/types/vehicle-list-item";

/**
 * Loads vehicles owned by the authenticated user (with month summary stub until spec 10).
 */
export function getVehicles(): Promise<IVehicleApiListItem[]> {
  return apiAgent.get<IVehicleApiListItem[]>("/api/v1/vehicles");
}
