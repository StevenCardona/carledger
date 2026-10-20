"use client";

import {
  useQuery,
  type UseQueryResult,
} from "@tanstack/react-query";
import { useAuth } from "@clerk/nextjs";

import { getVehicle } from "@/features/vehicles/shared/api/get-vehicle";
import { VEHICLE_DETAIL_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";
import type { IVehicleApiDetail } from "@/features/vehicles/shared/types/vehicle-detail";

/**
 * Fetches vehicle detail for the header. Waits for Clerk session.
 */
export function useVehicleDetail(
  vehicleId: string,
  enabled = true,
): UseQueryResult<IVehicleApiDetail, Error> {
  const { isLoaded, isSignedIn } = useAuth();

  return useQuery({
    queryKey: [...VEHICLE_DETAIL_QUERY_KEY, vehicleId],
    queryFn: () => getVehicle(vehicleId),
    enabled: enabled && isLoaded && Boolean(isSignedIn) && Boolean(vehicleId),
    retry: 1,
  });
}
