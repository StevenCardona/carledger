import { apiAgent } from "@/lib/api/api-agent";

export type VehicleRemovalReason = "sold" | "no_longer" | "mistake";

/**
 * Soft-deletes a vehicle with a required removal reason (VD-07).
 */
export function deleteVehicle(
  vehicleId: string,
  reason: VehicleRemovalReason,
): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/vehicles/${vehicleId}`, {
    params: { reason },
  });
}
