import type { FixedQuota } from '@/shared/models/fixedQuota'

/** `GET /api/people/{id}/summary?month=yyyy-MM` (BC-10, D-35): what the person delivered and owes. */
export interface PersonSummary {
  personId: string
  year: number
  month: number
  deliveredAmount: number
  quotasDue: number
  quotasMet: number
  owesAmount: number
  owedDates: string[]
  deliveredThisYear: number
  quotas: FixedQuota[]
}
