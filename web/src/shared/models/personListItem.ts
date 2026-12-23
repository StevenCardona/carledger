/** `PersonListItem` of `GET /api/people` (api-reference, BC-08); shared because the vehicle page assigns people. */
export interface PersonListItem {
  id: string
  fullName: string
  role: PersonRole
  status: PersonStatus
  isGenericClient: boolean
  currentVehicles: { vehicleId: string; plate: string; role: string }[]
  licenceStatus: DocumentStatus
  nextLicenceExpiry: string | null
  currentQuota: {
    fixedQuotaId: string
    vehicleId: string
    plate: string
    amount: number
    frequency: QuotaFrequency
  } | null
  quotaBalance: number
}

export type PersonRole = 'Driver' | 'Helper'

export type PersonStatus = 'Active' | 'Inactive'

/** The values of `Obligation.status`, also used for licences. */
export type DocumentStatus = 'Overdue' | 'DueSoon' | 'UpToDate' | 'NoData'

export type QuotaFrequency = 'Daily' | 'Weekly' | 'Biweekly' | 'Monthly'
