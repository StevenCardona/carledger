"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehiclePendingItems } from "@/features/vehicles/shared/api/get-vehicle-pending-items";
import { VEHICLE_PENDING_ITEMS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";

/**
 * Loads pending items for a vehicle.
 */
export function useVehiclePendingItems(
  vehicleId: string,
  enabled = true,
) {
  return useQuery({
    queryKey: [...VEHICLE_PENDING_ITEMS_QUERY_KEY, vehicleId],
    queryFn: () => getVehiclePendingItems(vehicleId, "pending"),
    enabled: enabled && Boolean(vehicleId),
  });
}
