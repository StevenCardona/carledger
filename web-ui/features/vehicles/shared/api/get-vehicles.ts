import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleApiListItem } from "@/features/vehicles/shared/types/vehicle-list-item";

/**
 * Loads vehicles owned by the authenticated user (with current-month summary).
 */
export function getVehicles(): Promise<IVehicleApiListItem[]> {
  return apiAgent.get<IVehicleApiListItem[]>("/api/v1/vehicles");
}
