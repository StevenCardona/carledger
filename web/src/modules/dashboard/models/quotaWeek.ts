/** `GET /api/dashboard/quota-week`: the incoming daily quotas, Monday to Sunday. */
export interface QuotaWeek {
  weekStart: string
  weekEnd: string
  quotas: WeekQuota[]
}

export interface WeekQuota {
  fixedQuotaId: string
  personId: string | null
  personName: string | null
  vehicleId: string
  plate: string
  amount: number
  days: WeekQuotaDay[]
  paidThisWeek: number
  owedThisWeek: number
}

export interface WeekQuotaDay {
  date: string
  state: WeekQuotaDayState
}

export type WeekQuotaDayState = 'Paid' | 'PartlyPaid' | 'NotPaid' | 'NotCharged' | 'Paused' | 'ToCome' | 'NoQuota'
