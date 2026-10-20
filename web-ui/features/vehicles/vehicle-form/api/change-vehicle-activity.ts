import { apiAgent } from "@/lib/api/api-agent";
import type { IChangeVehicleActivityBody } from "@/features/vehicles/vehicle-form/types/vehicle-write";

export function changeVehicleActivity(
  vehicleId: string,
  body: IChangeVehicleActivityBody,
): Promise<{ id: string }> {
  return apiAgent.post<{ id: string }>(
    `/api/v1/vehicles/${vehicleId}/activities`,
    body,
  );
}
