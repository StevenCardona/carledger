import { apiAgent } from "@/lib/api/api-agent";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";

/**
 * Upcoming pending items for Home / Lo que viene.
 */
export function getUpcomingPendingItems(params?: {
  vehicleId?: string | null;
  limit?: number;
}): Promise<IPendingItemApiItem[]> {
  const search = new URLSearchParams();
  if (params?.vehicleId) {
    search.set("vehicleId", params.vehicleId);
  }
  if (params?.limit != null) {
    search.set("limit", String(params.limit));
  }
  const query = search.toString();
  return apiAgent.get<IPendingItemApiItem[]>(
    `/api/v1/pending-items/upcoming${query ? `?${query}` : ""}`,
  );
}
