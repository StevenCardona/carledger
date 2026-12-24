import type { MonthlyResult, UpcomingItem } from '@/shared/models/monthFigures'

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
  /** Current assignments, main driver first. */
  assignedPeople: VehicleAssignedPerson[]
  /** This month's figures (BC-12). */
  figures: VehicleFigures | null
}

export interface VehicleAssignedPerson {
  personId: string
  fullName: string
  role: string
}

/** The month on a vehicle card: spent, received, result, km per gallon and the most urgent pending item. */
export interface VehicleFigures {
  spent: number
  received: number
  result: MonthlyResult
  /** Null without two full tanks. */
  kmPerUnit: number | null
  /** The first Vencido or Por vencer item; null when none. */
  mostUrgent: UpcomingItem | null
}

/** Service on the registration card: particular or público. */
export type ServiceType = 'Private' | 'Public'
