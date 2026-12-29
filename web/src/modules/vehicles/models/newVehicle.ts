import type { FuelType, MustMatchField } from './cardReading'
import type { ServiceType } from '@/shared/models/serviceType'

/** Body of `POST /api/vehicles`. */
export interface NewVehicle {
  cardReadingId: string
  plate: string | null
  vehicleClass: string | null
  service: ServiceType | null
  brand: string | null
  line: string | null
  year: number | null
  displacementCc: number | null
  fuel: FuelType | null
  axles: number | null
  type: string
  modality: string
  modalityDetails: ModalityDetails | null
  registrationMunicipalityId: string
  km: number
  isInMyName: boolean
  purchaseDate: string | null
  purchasePrice: number | null
  taxAppraisal: number | null
}

/** Optional details of what the vehicle does; only what the modality asks for is kept. */
export interface ModalityDetails {
  platforms: string[]
  company: string | null
  internalNumber: string | null
  operationCardNumber: string | null
  route: string | null
  clients: string[]
}

/** `201` answer of `POST /api/vehicles`. */
export interface CreatedVehicle {
  id: string
  plate: string
  makeName: string
  lineName: string
  year: number
  type: string
  isInUserName: boolean
}

/** One item of `fields` in a `vehicle.card_mismatch` error: both values as text, ready to show. */
export interface CardDifference {
  field: MustMatchField
  cardValue: string
  formValue: string
}
