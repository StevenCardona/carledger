import { apiAgent } from "@/lib/api/api-agent";
import type {
  IFleetApiItem,
  ISetFleetVehiclesBody,
} from "@/features/fleets/types/fleet";

/**
 * PUT /api/v1/fleets/{id}/vehicles
 */
export function setFleetVehicles(
  fleetId: string,
  body: ISetFleetVehiclesBody,
): Promise<IFleetApiItem> {
  return apiAgent.put<IFleetApiItem>(
    `/api/v1/fleets/${fleetId}/vehicles`,
    body,
  );
}
