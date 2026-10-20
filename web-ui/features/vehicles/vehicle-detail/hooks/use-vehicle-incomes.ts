"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleIncomes } from "@/features/vehicles/api/get-vehicle-incomes";
import { VEHICLE_INCOMES_QUERY_KEY } from "@/features/vehicles/constants/query-keys";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/types/vehicle-income";

/**
 * Loads incomes for a vehicle from GET /vehicles/{id}/incomes.
 */
export function useVehicleIncomes(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_INCOMES_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: (): Promise<IVehicleIncomeApiItem[]> =>
      getVehicleIncomes(vehicleId),
  });
}
