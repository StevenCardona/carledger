import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateIncomeScheduleBody,
  IIncomeScheduleApiItem,
} from "@/features/vehicles/shared/types/income-schedule";

/**
 * POST /api/v1/vehicles/{id}/income-schedules
 */
export function createVehicleIncomeSchedule(
  vehicleId: string,
  body: ICreateIncomeScheduleBody,
): Promise<IIncomeScheduleApiItem> {
  return apiAgent.post<IIncomeScheduleApiItem>(
    `/api/v1/vehicles/${vehicleId}/income-schedules`,
    body,
  );
}
