import { apiAgent } from "@/lib/api/api-agent";
import type { IFleetApiItem } from "@/features/fleets/types/fleet";

/**
 * GET /api/v1/fleets
 */
export function listFleets(): Promise<IFleetApiItem[]> {
  return apiAgent.get<IFleetApiItem[]>("/api/v1/fleets");
}
