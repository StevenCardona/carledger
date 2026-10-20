"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleExpenses } from "@/features/vehicles/shared/api/get-vehicle-expenses";
import { VEHICLE_EXPENSES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";

/**
 * Loads expenses for a vehicle filtered by inclusive date range.
 */
export function useVehiclePeriodExpenses(
  vehicleId: string | null,
  from: string,
  to: string,
  enabled = true,
) {
  return useQuery({
    queryKey: [...VEHICLE_EXPENSES_QUERY_KEY, vehicleId, from, to],
    enabled: enabled && Boolean(vehicleId) && Boolean(from) && Boolean(to),
    queryFn: (): Promise<IVehicleExpenseApiItem[]> =>
      getVehicleExpenses(vehicleId!, { from, to }),
  });
}
