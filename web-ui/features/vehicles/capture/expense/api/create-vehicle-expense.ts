import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateExpenseBody,
  ICreateExpenseResult,
} from "@/features/vehicles/capture/expense/types/expense-write";

/**
 * Creates an expense for a vehicle owned by the authenticated user.
 */
export function createVehicleExpense(
  vehicleId: string,
  body: ICreateExpenseBody,
): Promise<ICreateExpenseResult> {
  return apiAgent.post<ICreateExpenseResult>(
    `/api/v1/vehicles/${vehicleId}/expenses`,
    body,
  );
}
