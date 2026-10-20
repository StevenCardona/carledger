import { apiAgent } from "@/lib/api/api-agent";
import type { IVehicleAttachmentApiItem } from "@/features/vehicles/shared/types/vehicle-attachment";

export type AttachmentUploadType = "invoice" | "document" | "vehicle_photo";

/**
 * Uploads a file for a vehicle (multipart).
 */
export function createAttachment(
  vehicleId: string,
  file: File,
  type: AttachmentUploadType,
  related?: { relatedEntityType?: string; relatedEntityId?: string },
): Promise<IVehicleAttachmentApiItem> {
  const formData = new FormData();
  formData.append("file", file);
  formData.append("vehicleId", vehicleId);
  formData.append("type", type);
  if (related?.relatedEntityType) {
    formData.append("relatedEntityType", related.relatedEntityType);
  }
  if (related?.relatedEntityId) {
    formData.append("relatedEntityId", related.relatedEntityId);
  }
  return apiAgent.postFormData<IVehicleAttachmentApiItem>(
    "/api/v1/attachments",
    formData,
  );
}
