import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleExpenseApiItem } from "@/features/vehicles/shared/types/vehicle-expense";

export interface IGetVehicleExpensesParams {
  from?: string;
  to?: string;
}

/**
 * Lists expenses for a vehicle owned by the authenticated user.
 */
export function getVehicleExpenses(
  vehicleId: string,
  params?: IGetVehicleExpensesParams,
): Promise<IVehicleExpenseApiItem[]> {
  return apiAgent.get<IVehicleExpenseApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/expenses`,
    {
      params: {
        from: params?.from,
        to: params?.to,
      },
    },
  );
}
