import type { CategoryAmount, MonthlyResult, PreviousMonth } from '@/shared/models/monthFigures'
import type { ServiceType } from '@/shared/models/serviceType'

/** `GET /api/dashboard/summary` (api-reference, BC-12): the month of every vehicle. */
export interface DashboardSummary {
  year: number
  month: number
  received: number
  spent: number
  leftOver: number
  result: MonthlyResult
  /** Balance of the quotas people pay the user. */
  owedToYou: number
  mainDebtor: MainDebtor | null
  /** Balance of the quotas the user pays. */
  youOwe: number
  /** Null when the previous month is not complete. */
  previous: PreviousMonth | null
  /** Most left over first. */
  vehicles: VehicleMonth[]
  byCategory: CategoryAmount[]
}

/** Who owes the user the most. */
export interface MainDebtor {
  personId: string
  personName: string
  amount: number
}

/** One vehicle in "¿Cuál vehículo te deja más?". */
export interface VehicleMonth {
  vehicleId: string
  plate: string
  municipalityName: string
  service: ServiceType
  makeName: string
  lineName: string
  coverPhotoId: string | null
  use: 'Personal' | 'Business'
  received: number
  spent: number
  leftOver: number
  result: MonthlyResult
}
