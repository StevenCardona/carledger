import type { ObligationType, UpcomingItem } from './vehicleSummary'

/** `Obligation` of `GET /api/vehicles/{id}/obligations` (api-reference, BC-07). */
export interface Obligation {
  type: ObligationType
  status: UpcomingItem['status']
  nextDueDate: string | null
  lastPaidOn: string | null
  lastPaidAmount: number | null
  /** Null = "Sin datos": no amount is verified for the city yet. */
  estimatedAnnualAmount: number | null
  /** Null = the payment needs `validUntil`. */
  periodMonths: number | null
  /** False for documents that are only a date (useful life). */
  isPayable: boolean
  ruleId: string
  source: string
  sourceUrl: string | null
  help: string
}

/** Body of `POST /api/vehicles/{id}/obligations/{type}/payment`. */
export interface ObligationPayment {
  amount: number
  paidOn: string
  validUntil: string | null
}

/** `GET /api/vehicles/{id}/restrictions/today`: pico y placa; nothing is shown without a rule. */
export interface TodayRestriction {
  date: string
  hasRule: boolean
  isRestricted: boolean
}
