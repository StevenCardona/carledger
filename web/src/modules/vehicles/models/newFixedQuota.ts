import type { QuotaDirection } from '@/shared/models/fixedQuota'
import type { QuotaFrequency } from '@/shared/models/personListItem'

/** Body of `POST /api/vehicles/{id}/fixed-quotas`. */
export interface NewFixedQuota {
  direction: QuotaDirection
  personId: string | null
  counterpartyName: string | null
  expenseConceptId: string | null
  amount: number
  frequency: QuotaFrequency
  /** `"Monday, Tuesday"`; only for daily quotas. */
  applicableDays: string | null
  startDate: string | null
  endDate: string | null
  totalQuotas: number | null
}
