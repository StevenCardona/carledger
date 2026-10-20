import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleIncomeApiItem } from "@/features/vehicles/shared/types/vehicle-income";

export interface IGetVehicleIncomesParams {
  from?: string;
  to?: string;
}

/**
 * Lists incomes for a vehicle owned by the authenticated user.
 */
export function getVehicleIncomes(
  vehicleId: string,
  params?: IGetVehicleIncomesParams,
): Promise<IVehicleIncomeApiItem[]> {
  return apiAgent.get<IVehicleIncomeApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/incomes`,
    {
      params: {
        from: params?.from,
        to: params?.to,
      },
    },
  );
}
