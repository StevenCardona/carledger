import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleFuelLogApiItem } from "@/features/vehicles/shared/types/vehicle-fuel-log";

export interface IUpdateFuelLogBody {
  date: string;
  odometer: number;
  gallons: number;
  amount?: number;
  pricePerGallon?: number;
  isFullTank: boolean;
  fuelType?: string;
  stationProviderId?: string | null;
}

/**
 * Updates a fuel log via PUT /fuel-logs/{id}.
 */
export function updateFuelLog(
  fuelLogId: string,
  body: IUpdateFuelLogBody,
): Promise<IVehicleFuelLogApiItem> {
  return apiAgent.put<IVehicleFuelLogApiItem>(
    `/api/v1/fuel-logs/${fuelLogId}`,
    body,
  );
}
