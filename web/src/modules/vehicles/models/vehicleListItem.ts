/** `VehicleListItem` of `GET /api/vehicles` (api-reference, Manage vehicles). */
export interface VehicleListItem {
  id: string
  makeName: string
  lineName: string
  year: number
  plate: string
  municipalityName: string
  type: string
  service: ServiceType
  modality: string
  currentKm: number
  status: string
  isInUserName: boolean
  coverPhotoId: string | null
  photoIds: string[]
}

/** Service on the registration card: particular or público. */
export type ServiceType = 'Private' | 'Public'
