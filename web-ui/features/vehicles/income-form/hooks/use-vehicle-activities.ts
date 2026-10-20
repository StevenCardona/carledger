"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleActivities } from "@/features/vehicles/api/get-vehicle-activities";
import { VEHICLE_ACTIVITIES_QUERY_KEY } from "@/features/vehicles/constants/query-keys";
import type { IVehicleActivityApiItem } from "@/features/vehicles/types/vehicle-activity";

/**
 * Loads activities for a vehicle from GET /vehicles/{id}/activities.
 */
export function useVehicleActivities(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_ACTIVITIES_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: (): Promise<IVehicleActivityApiItem[]> =>
      getVehicleActivities(vehicleId),
  });
}
