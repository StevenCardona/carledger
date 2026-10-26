"use client";

import { useQuery } from "@tanstack/react-query";

import { getUpcomingPendingItems } from "@/features/vehicles/shared/api/get-upcoming-pending-items";
import { UPCOMING_PENDING_ITEMS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";

/**
 * Loads upcoming pending items across vehicles.
 */
export function useUpcomingPendingItems(
  vehicleId?: string | null,
  limit = 10,
  enabled = true,
) {
  return useQuery({
    queryKey: [...UPCOMING_PENDING_ITEMS_QUERY_KEY, vehicleId ?? "all", limit],
    queryFn: () =>
      getUpcomingPendingItems({
        vehicleId: vehicleId || undefined,
        limit,
      }),
    enabled,
  });
}
