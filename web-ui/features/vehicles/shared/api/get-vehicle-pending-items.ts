import { apiAgent } from "@/lib/api/api-agent";
import type { IPendingItemApiItem } from "@/features/vehicles/shared/types/pending-item";

/**
 * Lists pending items for a vehicle.
 */
export function getVehiclePendingItems(
  vehicleId: string,
  status: "pending" | "done" | "all" = "pending",
): Promise<IPendingItemApiItem[]> {
  const search = new URLSearchParams();
  if (status !== "pending") {
    search.set("status", status);
  }
  const query = search.toString();
  return apiAgent.get<IPendingItemApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/pending-items${query ? `?${query}` : ""}`,
  );
}
