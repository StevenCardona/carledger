import type { FixedQuota } from './fixedQuota'

/** `GET /api/fixed-quotas/{id}/periods`: each due quota and what happened (default: the last 90 days). */
export interface QuotaPeriods {
  quota: FixedQuota
  from: string
  to: string
  periods: QuotaPeriod[]
  events: QuotaEvent[]
}

export interface QuotaPeriod {
  dueDate: string
  number: number
  amount: number
  paid: number
  owed: number
  state: QuotaPeriodState
}

export type QuotaPeriodState = 'Paid' | 'PartlyPaid' | 'NotPaid' | 'NotApplicable' | 'Paused'

export interface QuotaEvent {
  id: string
  date: string
  type: QuotaEventType
  amount: number | null
  note: string | null
}

export type QuotaEventType = QuotaExceptionType | 'AmountChange' | 'Pause' | 'Resume'

/** The exceptions a user records with one tap (wireframe 11, "Excepción de cuota"). */
export type QuotaExceptionType = 'NotPaid' | 'PartialPayment' | 'NotApplicable' | 'DebtPayment' | 'Forgiveness'

/** Body of `POST /api/fixed-quotas/{id}/entries`. */
export interface NewQuotaEntry {
  type: QuotaExceptionType
  date: string | null
  amount: number | null
  note: string | null
}
