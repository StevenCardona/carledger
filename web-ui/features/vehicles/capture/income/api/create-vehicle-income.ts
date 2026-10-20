import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateIncomeBody,
  ICreateIncomeResult,
} from "@/features/vehicles/capture/income/types/income-write";

/**
 * Creates an income for a vehicle owned by the authenticated user.
 */
export function createVehicleIncome(
  vehicleId: string,
  body: ICreateIncomeBody,
): Promise<ICreateIncomeResult> {
  return apiAgent.post<ICreateIncomeResult>(
    `/api/v1/vehicles/${vehicleId}/incomes`,
    body,
  );
}
