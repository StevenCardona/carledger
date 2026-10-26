import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICompletePendingItemBody,
  ICompletePendingItemResult,
} from "@/features/vehicles/shared/types/pending-item";

/**
 * Completes a pending item (optionally creating/linking an expense).
 */
export function completePendingItem(
  pendingItemId: string,
  body: ICompletePendingItemBody,
): Promise<ICompletePendingItemResult> {
  return apiAgent.post<ICompletePendingItemResult>(
    `/api/v1/pending-items/${pendingItemId}/complete`,
    body,
  );
}
