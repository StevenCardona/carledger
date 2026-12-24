import type { ObligationType } from '@/shared/models/monthFigures'

/** `GET /api/dashboard/forecast`: "Vas a necesitar" for the next 30 days. */
export interface Forecast {
  from: string
  to: string
  total: number
  /** Some items have no amount yet (`amount` null). */
  hasUnknownAmounts: boolean
  items: ForecastItem[]
}

export interface ForecastItem {
  kind: 'Obligation' | 'Quota'
  date: string
  amount: number | null
  vehicleId: string
  plate: string
  obligationType: ObligationType | null
  fixedQuotaId: string | null
  counterpartyName: string | null
}
