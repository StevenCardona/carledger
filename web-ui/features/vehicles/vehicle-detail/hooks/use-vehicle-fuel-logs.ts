"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleFuelLogs } from "@/features/vehicles/shared/api/get-vehicle-fuel-logs";
import { VEHICLE_FUEL_LOGS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";

/**
 * Loads fuel logs for a vehicle.
 */
export function useVehicleFuelLogs(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_FUEL_LOGS_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: () => getVehicleFuelLogs(vehicleId),
  });
}
