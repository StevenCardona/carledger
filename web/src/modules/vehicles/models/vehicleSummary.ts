import type { CategoryAmount, MonthlyResult, PreviousMonth, UpcomingItem } from '@/shared/models/monthFigures'

export type {
  CategoryAmount,
  MonthlyResult,
  ObligationType,
  PreviousMonth,
  TrendMonth,
  UpcomingItem,
} from '@/shared/models/monthFigures'

/** `GET /api/vehicles/{id}/summary` (api-reference, BC-12): this month's figures of one vehicle. */
export interface VehicleSummary {
  vehicleId: string
  year: number
  month: number
  received: number
  spent: number
  leftOver: number
  result: MonthlyResult
  /** Only when the previous month is complete; differences in pesos. */
  previous: PreviousMonth | null
  kmPerUnit: number | null
  monthKm: number | null
  costPerKm: number | null
  ownershipMonthlyCost: number | null
  usageMonthlyCost: number | null
  byCategory: CategoryAmount[]
  /** The vehicle's Vencido and Por vencer items. */
  upcoming: UpcomingItem[]
}
