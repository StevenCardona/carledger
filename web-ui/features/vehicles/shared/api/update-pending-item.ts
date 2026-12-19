import { apiAgent } from "@/lib/api/api-agent";
import type {
  IPendingItemApiItem,
  IUpdatePendingItemBody,
} from "@/features/vehicles/shared/types/pending-item";

/**
 * Updates a pending item.
 */
export function updatePendingItem(
  pendingItemId: string,
  body: IUpdatePendingItemBody,
): Promise<IPendingItemApiItem> {
  return apiAgent.put<IPendingItemApiItem>(
    `/api/v1/pending-items/${pendingItemId}`,
    body,
  );
}
