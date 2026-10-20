"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleAttachments } from "@/features/vehicles/shared/api/get-vehicle-attachments";
import { VEHICLE_ATTACHMENTS_QUERY_KEY } from "@/features/vehicles/shared/constants/query-keys";

/**
 * Loads attachments for a vehicle.
 */
export function useVehicleAttachments(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_ATTACHMENTS_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: () => getVehicleAttachments(vehicleId),
  });
}
