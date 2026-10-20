"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicles } from "@/features/vehicles/shared/api/get-vehicles";
import { VEHICLES_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import {
  mapApiVehicleToListItem,
  type IVehicleListItem,
} from "@/features/vehicles/shared/types/vehicle-list-item";

/**
 * Loads the authenticated user's vehicles from GET /vehicles.
 */
export function useVehicles(enabled = true) {
  return useQuery({
    queryKey: VEHICLES_QUERY_KEY,
    enabled,
    queryFn: async (): Promise<IVehicleListItem[]> => {
      const items = await getVehicles();
      return items.map(mapApiVehicleToListItem);
    },
  });
}
