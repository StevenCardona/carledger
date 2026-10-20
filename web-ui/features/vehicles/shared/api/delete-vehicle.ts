import { apiAgent } from "@/lib/api/api-agent";

/**
 * Soft-deletes a vehicle owned by the authenticated user.
 */
export function deleteVehicle(vehicleId: string): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/vehicles/${vehicleId}`);
}
