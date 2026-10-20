import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleAttachmentApiItem } from "@/features/vehicles/shared/types/vehicle-attachment";

/**
 * Lists attachments for a vehicle owned by the authenticated user.
 */
export function getVehicleAttachments(
  vehicleId: string,
): Promise<IVehicleAttachmentApiItem[]> {
  return apiAgent.get<IVehicleAttachmentApiItem[]>(
    `/api/v1/vehicles/${vehicleId}/attachments`,
  );
}
