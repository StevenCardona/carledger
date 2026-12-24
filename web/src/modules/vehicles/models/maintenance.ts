import type { DocumentStatus } from '@/shared/models/personListItem'

/** `GET /api/catalog/maintenance-types`, in catalog order; "Otro" requires a description. */
export interface MaintenanceType {
  id: string
  code: string
  name: string
  requiresDescription: boolean
}

/** `MaintenancePlan` (BC-11): computed on read from reference intervals plus the user's changes. */
export interface MaintenancePlan {
  vehicleId: string
  /** "Intervalos de referencia: revisa el manual…". */
  note: string
  currentKm: number | null
  kmPerDay: number | null
  items: MaintenancePlanItem[]
}

export interface MaintenancePlanItem {
  maintenanceTypeId: string
  code: string
  name: string
  intervalKm: number | null
  intervalMonths: number | null
  isActive: boolean
  isCustomized: boolean
  lastDate: string | null
  lastKm: number | null
  lastSource: 'Record' | 'Entered' | null
  dueKm: number | null
  remainingKm: number | null
  dueDate: string | null
  estimatedDate: string | null
  nextDate: string | null
  status: DocumentStatus
}

/** Body of `PUT /api/vehicles/{id}/maintenance-plan/{maintenanceTypeId}`: replaces every field. */
export interface PlanItemChange {
  intervalKm: number | null
  intervalMonths: number | null
  isActive: boolean
  lastDoneDate: string | null
  lastDoneKm: number | null
}

/** Body of `POST /api/vehicles/{id}/maintenance`. */
export interface NewMaintenance {
  items: { maintenanceTypeId: string; otherDescription: string | null }[]
  totalCost: number
  km: number | null
  date: string | null
  workshopName: string | null
  partsCost: number | null
  laborCost: number | null
  durationHours: number | null
  isCorrective: boolean
  note: string | null
}

export interface Workshop {
  id: string
  name: string
  city: string | null
}

/** Two workshops at least 15 % apart for the same maintenance type. */
export interface WorkshopComparison {
  maintenanceTypeId: string
  code: string
  name: string
  expensiveWorkshopId: string
  expensiveWorkshopName: string
  expensivePrice: number
  cheapWorkshopId: string
  cheapWorkshopName: string
  cheapPrice: number
  difference: number
}
