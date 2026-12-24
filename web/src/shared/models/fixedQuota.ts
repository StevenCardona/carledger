import type { QuotaFrequency } from './personListItem'

/** `FixedQuota` (api-reference, BC-10): configured once, every quota assumed paid; only exceptions are recorded. */
export interface FixedQuota {
  id: string
  vehicleId: string
  plate: string
  direction: QuotaDirection
  personId: string | null
  personName: string | null
  counterpartyName: string | null
  expenseConceptId: string | null
  expenseConceptName: string | null
  startingAmount: number
  currentAmount: number
  frequency: QuotaFrequency
  /** Flags as `"Monday, Tuesday"`; only daily quotas use them. */
  applicableDays: string
  startDate: string
  endDate: string | null
  totalQuotas: number | null
  quotasCounted: number
  isComplete: boolean
  status: FixedQuotaStatus
  /** What is owed today. */
  balance: number
  /** The due dates still owed, oldest first. */
  owedDates: string[]
}

/** `Incoming`: a person pays the user. `Outgoing`: the user pays. */
export type QuotaDirection = 'Incoming' | 'Outgoing'

export type FixedQuotaStatus = 'Active' | 'Paused' | 'Ended'
