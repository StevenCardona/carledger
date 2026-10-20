"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleExpenses } from "@/features/vehicles/shared/api/get-vehicle-expenses";
import { VEHICLE_EXPENSES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";

/**
 * Loads expenses for a vehicle from GET /vehicles/{id}/expenses.
 */
export function useVehicleExpenses(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_EXPENSES_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: (): Promise<IVehicleExpenseApiItem[]> =>
      getVehicleExpenses(vehicleId),
  });
}
