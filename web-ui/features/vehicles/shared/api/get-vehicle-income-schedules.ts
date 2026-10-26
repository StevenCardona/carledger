import { apiAgent } from "@/lib/api/api-agent";
import type { IIncomeScheduleApiItem } from "@/features/vehicles/shared/types/income-schedule";

/**
 * GET /api/v1/vehicles/{id}/income-schedules
 */
export function getVehicleIncomeSchedules(
  vehicleId: string,
): Promise<IIncomeScheduleApiItem[]> {
  return apiAgent.get<IIncomeScheduleApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/income-schedules`,
  );
}
