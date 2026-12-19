import { apiAgent } from "@/lib/api/api-agent";
import type {
  IIncomeScheduleApiItem,
  IUpdateIncomeScheduleBody,
} from "@/features/vehicles/shared/types/income-schedule";

/**
 * PUT /api/v1/income-schedules/{id}
 */
export function updateIncomeSchedule(
  scheduleId: string,
  body: IUpdateIncomeScheduleBody,
): Promise<IIncomeScheduleApiItem> {
  return apiAgent.put<IIncomeScheduleApiItem>(
    `/api/v1/income-schedules/${scheduleId}`,
    body,
  );
}
