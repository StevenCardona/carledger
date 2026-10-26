import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreatePendingItemBody,
  IPendingItemApiItem,
} from "@/features/vehicles/shared/types/pending-item";

/**
 * Creates a pending item on a vehicle.
 */
export function createPendingItem(
  vehicleId: string,
  body: ICreatePendingItemBody,
): Promise<IPendingItemApiItem> {
  return apiAgent.post<IPendingItemApiItem>(
    `/api/v1/vehicles/${vehicleId}/pending-items`,
    body,
  );
}
