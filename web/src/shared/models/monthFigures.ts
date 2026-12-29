import type { ServiceType } from './serviceType'

/** Month figures shared by Inicio and the vehicle page (api-reference, BC-12). */
export interface MonthlyResult {
  kind: 'Profit' | 'Loss' | 'NetCost' | 'None'
  leftOver: number
  amount: number
}

export interface PreviousMonth {
  received: number
  spent: number
  leftOver: number
  receivedDifference: number
  spentDifference: number
  leftOverDifference: number
}

export interface CategoryAmount {
  code: string
  name: string
  amount: number
}

/** `UpcomingItem` (api-reference, BC-12). */
export interface UpcomingItem {
  kind: 'Obligation' | 'UsefulLife' | 'Maintenance' | 'Licence' | 'Quota'
  status: 'Overdue' | 'DueSoon' | 'UpToDate' | 'NoData'
  dueDate: string | null
  remainingKm: number | null
  vehicleId: string | null
  plate: string | null
  /** City of registration and service, for the plate; null without a vehicle. */
  municipalityName: string | null
  service: ServiceType | null
  obligationType: ObligationType | null
  maintenanceTypeId: string | null
  maintenanceName: string | null
  personId: string | null
  personName: string | null
  licenceCategory: string | null
  fixedQuotaId: string | null
  quotaDirection: 'Incoming' | 'Outgoing' | null
  counterpartyName: string | null
  amount: number | null
}

/** Legal documents a vehicle may need (api-reference, BC-07). */
export type ObligationType =
  | 'Soat'
  | 'TechnicalInspection'
  | 'VehicleTax'
  | 'CirculationTax'
  | 'TrafficLights'
  | 'LiabilityPolicies'
  | 'OperationCard'
  | 'PreventiveReview'
  | 'UsefulLife'
  | 'FireExtinguisher'
  | 'DrivingLicence'

/** One month of `GET /api/dashboard/trend`, oldest first. */
export interface TrendMonth {
  year: number
  month: number
  received: number
  spent: number
}
