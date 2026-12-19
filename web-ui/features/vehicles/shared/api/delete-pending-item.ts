import { apiAgent } from "@/lib/api/api-agent";

/**
 * Soft-deletes a pending item.
 */
export function deletePendingItem(pendingItemId: string): Promise<void> {
  return apiAgent.delete<void>(`/api/v1/pending-items/${pendingItemId}`);
}
