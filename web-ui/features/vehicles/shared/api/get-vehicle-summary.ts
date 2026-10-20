import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleSummaryApiItem } from "@/features/vehicles/shared/types/vehicle-summary";

export interface IGetVehicleSummaryParams {
  from: string;
  to: string;
}

/**
 * Loads deterministic period summary for a vehicle.
 */
export function getVehicleSummary(
  vehicleId: string,
  params: IGetVehicleSummaryParams,
): Promise<IVehicleSummaryApiItem> {
  return apiAgent.get<IVehicleSummaryApiItem>(
    `/api/v1/vehicles/${vehicleId}/summary`,
    { params: { from: params.from, to: params.to } },
  );
}
