"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleRecurringCosts } from "@/features/vehicles/reminders/api/get-vehicle-recurring-costs";
import { VEHICLE_RECURRING_COSTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleRecurringCostApiItem } from "@/features/vehicles/reminders/types/vehicle-recurring-cost";

/**
 * Loads recurring costs for a vehicle from GET /vehicles/{id}/recurring-costs.
 */
export function useVehicleRecurringCosts(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_RECURRING_COSTS_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: (): Promise<IVehicleRecurringCostApiItem[]> =>
      getVehicleRecurringCosts(vehicleId),
  });
}
