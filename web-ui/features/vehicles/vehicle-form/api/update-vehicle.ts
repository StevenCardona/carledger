import { apiAgent } from "@/lib/api/api-agent";
import type {
  IUpdateVehicleBody,
  IVehicleWriteResult,
} from "@/features/vehicles/vehicle-form/types/vehicle-write";

export function updateVehicle(
  id: string,
  body: IUpdateVehicleBody,
): Promise<IVehicleWriteResult> {
  return apiAgent.put<IVehicleWriteResult>(`/api/v1/vehicles/${id}`, body);
}
