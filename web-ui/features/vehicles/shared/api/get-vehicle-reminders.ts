import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleReminderApiItem } from "@/features/vehicles/shared/types/vehicle-reminder";

/**
 * Lists reminders for a vehicle owned by the authenticated user.
 */
export function getVehicleReminders(
  vehicleId: string,
): Promise<IVehicleReminderApiItem[]> {
  return apiAgent.get<IVehicleReminderApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/reminders`,
  );
}
