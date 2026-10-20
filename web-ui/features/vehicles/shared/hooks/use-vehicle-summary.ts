"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleSummary } from "@/features/vehicles/shared/api/get-vehicle-summary";
import { VEHICLE_SUMMARY_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/shared/types/vehicle-summary";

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
