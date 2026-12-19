import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateVehiclePolicyBody,
  IVehiclePolicyApiItem,
} from "@/features/vehicles/shared/types/vehicle-policy";

/**
 * POST /api/v1/vehicles/{id}/policies
 */
export function createVehiclePolicy(
  vehicleId: string,
  body: ICreateVehiclePolicyBody,
): Promise<IVehiclePolicyApiItem> {
  return apiAgent.post<IVehiclePolicyApiItem>(
    `/api/v1/vehicles/${vehicleId}/policies`,
    body,
  );
}
