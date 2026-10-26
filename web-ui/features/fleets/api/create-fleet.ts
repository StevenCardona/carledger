import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateFleetBody,
  IFleetApiItem,
} from "@/features/fleets/types/fleet";

/**
 * POST /api/v1/fleets
 */
export function createFleet(body: ICreateFleetBody): Promise<IFleetApiItem> {
  return apiAgent.post<IFleetApiItem>("/api/v1/fleets", body);
}
