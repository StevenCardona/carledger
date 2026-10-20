import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateFuelLogBody,
  ICreateFuelLogResult,
} from "@/features/vehicles/capture/fuel/types/fuel-write";

/**
 * Creates a fuel fill-up (and linked fuel expense) for a vehicle.
 */
export function createVehicleFuelLog(
  vehicleId: string,
  body: ICreateFuelLogBody,
): Promise<ICreateFuelLogResult> {
  return apiAgent.post<ICreateFuelLogResult>(
    `/api/v1/vehicles/${vehicleId}/fuel-logs`,
    body,
  );
}
