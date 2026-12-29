import type { ServiceType } from './serviceType'

/** `PersonListItem` of `GET /api/people` (api-reference, BC-08); shared because the vehicle page assigns people. */
export interface PersonListItem {
  id: string
  fullName: string
  role: PersonRole
  status: PersonStatus
  isGenericClient: boolean
  currentVehicles: PersonCurrentVehicle[]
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

export interface PersonCurrentVehicle {
  vehicleId: string
  plate: string
  municipalityName: string
  service: ServiceType
  coverPhotoId: string | null
  role: string
}

export type PersonRole = 'Driver' | 'Helper'

export type PersonStatus = 'Active' | 'Inactive'

/** The values of `Obligation.status`, also used for licences. */
export type DocumentStatus = 'Overdue' | 'DueSoon' | 'UpToDate' | 'NoData'

export type QuotaFrequency = 'Daily' | 'Weekly' | 'Biweekly' | 'Monthly'
