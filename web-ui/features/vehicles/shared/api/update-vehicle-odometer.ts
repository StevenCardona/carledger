import { apiAgent } from "@/lib/api/api-agent";

export interface IUpdateVehicleOdometerBody {
  odometerKm: number;
  date?: string | null;
}

export interface IUpdateVehicleOdometerResult {
  vehicleId: string;
  odometerKm: number;
  previousOdometerKm: number;
  date: string;
}

/**
 * PATCH /vehicles/{id}/odometer.
 */
export function updateVehicleOdometer(
  vehicleId: string,
  body: IUpdateVehicleOdometerBody,
): Promise<IUpdateVehicleOdometerResult> {
  return apiAgent.patch<IUpdateVehicleOdometerResult>(
    `/api/v1/vehicles/${vehicleId}/odometer`,
    body,
  );
}
