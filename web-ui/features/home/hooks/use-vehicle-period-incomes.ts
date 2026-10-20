"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleIncomes } from "@/features/vehicles/shared/api/get-vehicle-incomes";
import { VEHICLE_INCOMES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";

/**
 * Loads incomes for a vehicle filtered by inclusive date range.
 */
export function useVehiclePeriodIncomes(
  vehicleId: string | null,
  from: string,
  to: string,
  enabled = true,
) {
  return useQuery({
    queryKey: [...VEHICLE_INCOMES_QUERY_KEY, vehicleId, from, to],
    enabled: enabled && Boolean(vehicleId) && Boolean(from) && Boolean(to),
    queryFn: (): Promise<IVehicleIncomeApiItem[]> =>
      getVehicleIncomes(vehicleId!, { from, to }),
  });
}
