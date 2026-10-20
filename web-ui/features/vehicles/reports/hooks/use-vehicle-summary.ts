"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleSummary } from "@/features/vehicles/api/get-vehicle-summary";
import { VEHICLE_SUMMARY_QUERY_KEY } from "@/features/vehicles/constants/query-keys";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/types/vehicle-summary";

/**
 * Loads GET /vehicles/{id}/summary for a date range.
 */
export function useVehicleSummary(
  vehicleId: string | null,
  from: string,
  to: string,
  enabled = true,
) {
  return useQuery({
    queryKey: [...VEHICLE_SUMMARY_QUERY_KEY, vehicleId, from, to],
    enabled: enabled && Boolean(vehicleId) && Boolean(from) && Boolean(to),
    queryFn: (): Promise<IVehicleSummaryApiItem> =>
      getVehicleSummary(vehicleId!, { from, to }),
  });
}
