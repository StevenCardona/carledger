import { apiAgent } from "@/lib/api/api-agent";

/**
 * DELETE /api/v1/fleets/{id}
 */
export function deleteFleet(fleetId: string): Promise<{ fleetId: string }> {
  return apiAgent.delete<{ fleetId: string }>(`/api/v1/fleets/${fleetId}`);
}
