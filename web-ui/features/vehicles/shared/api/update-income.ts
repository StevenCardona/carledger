import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";

export interface IUpdateIncomeBody {
  amount: number;
  currency: "COP";
  date: string;
  period?: string | null;
  description?: string | null;
  activityId?: string | null;
  odometer?: number | null;
}

/**
 * Updates an income owned by the authenticated user.
 */
export function updateIncome(
  incomeId: string,
  body: IUpdateIncomeBody,
): Promise<IVehicleIncomeApiItem> {
  return apiAgent.put<IVehicleIncomeApiItem>(`/api/v1/incomes/${incomeId}`, body);
}
