export interface IVehicleAttachmentApiItem {
  id: string;
  vehicleId: string;
  type: string;
  contentType: string;
  sizeBytes: number;
  url: string;
  relatedEntityType: string | null;
  relatedEntityId: string | null;
}
