"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleIncomes } from "@/features/vehicles/shared/api/get-vehicle-incomes";
import { VEHICLE_INCOMES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";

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
