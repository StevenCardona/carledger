import { apiAgent } from "@/lib/api/api-agent";
import type {
  ICreateVehicleBody,
  IVehicleWriteResult,
} from "@/features/vehicles/vehicle-form/types/vehicle-write";

export function createVehicle(
  body: ICreateVehicleBody,
): Promise<IVehicleWriteResult> {
  return apiAgent.post<IVehicleWriteResult>("/api/v1/vehicles", body);
}
