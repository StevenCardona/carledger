import { apiAgent } from "@/lib/api/api-agent";

/**
 * DELETE /api/v1/vehicles/{id}/members/{memberId}
 */
export function revokeVehicleMember(
  vehicleId: string,
  memberId: string,
): Promise<{ memberId: string }> {
  return apiAgent.delete<{ memberId: string }>(
    `/api/v1/vehicles/${vehicleId}/members/${memberId}`,
  );
}
