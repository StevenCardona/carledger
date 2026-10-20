import { apiAgent } from "@/lib/api/api-agent";
import type {
  IUpdateReminderBody,
  IVehicleReminderApiItem,
} from "@/features/vehicles/shared/types/vehicle-reminder";

/**
 * Updates a reminder owned by the authenticated user.
 */
export function updateReminder(
  reminderId: string,
  body: IUpdateReminderBody,
): Promise<IVehicleReminderApiItem> {
  return apiAgent.put<IVehicleReminderApiItem>(
    `/api/v1/reminders/${reminderId}`,
    body,
  );
}
