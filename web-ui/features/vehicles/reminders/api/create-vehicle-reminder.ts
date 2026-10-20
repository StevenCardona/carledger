import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateReminderBody,
  IVehicleReminderApiItem,
} from "@/features/vehicles/shared/types/vehicle-reminder";

/**
 * Creates a reminder for a vehicle owned by the authenticated user.
 */
export function createVehicleReminder(
  vehicleId: string,
  body: ICreateReminderBody,
): Promise<IVehicleReminderApiItem> {
  return apiAgent.post<IVehicleReminderApiItem>(
    `/api/v1/vehicles/${vehicleId}/reminders`,
    body,
  );
}
