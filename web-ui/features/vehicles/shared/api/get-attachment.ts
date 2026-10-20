import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleAttachmentApiItem } from "@/features/vehicles/shared/types/vehicle-attachment";

/**
 * Loads attachment metadata and a short-lived read URL.
 */
export function getAttachment(
  attachmentId: string,
): Promise<IVehicleAttachmentApiItem> {
  return apiAgent.get<IVehicleAttachmentApiItem>(
    `/api/v1/attachments/${attachmentId}`,
  );
}
