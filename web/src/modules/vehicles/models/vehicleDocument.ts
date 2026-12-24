/** A confirmed registration card of the vehicle, newest first (`GET /api/vehicles/{id}/documents`). */
export interface VehicleDocument {
  documentId: string
  uploadedAt: string
  isCurrent: boolean
}

export type DocumentSide = 'front' | 'back'
