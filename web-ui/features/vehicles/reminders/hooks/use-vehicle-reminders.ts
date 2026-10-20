"use client";

import { useQuery } from "@tanstack/react-query";

import { getVehicleReminders } from "@/features/vehicles/api/get-vehicle-reminders";
import { VEHICLE_REMINDERS_QUERY_KEY } from "@/features/vehicles/constants/query-keys";
import type { IVehicleReminderApiItem } from "@/features/vehicles/types/vehicle-reminder";

/**
 * Loads reminders for a vehicle from GET /vehicles/{id}/reminders.
 */
export function useVehicleReminders(vehicleId: string, enabled = true) {
  return useQuery({
    queryKey: [...VEHICLE_REMINDERS_QUERY_KEY, vehicleId],
    enabled: enabled && Boolean(vehicleId),
    queryFn: (): Promise<IVehicleReminderApiItem[]> =>
      getVehicleReminders(vehicleId),
  });
}
