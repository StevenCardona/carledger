import type { FuelType } from './cardReading'
import type { ModalityDetails, NewVehicle } from './newVehicle'
import type { ServiceType } from '@/shared/models/serviceType'

/** `VehicleDetail` of `GET /api/vehicles/{id}` (api-reference, Manage vehicles). The card owner is never returned. */
export interface VehicleDetail {
  id: string
  makeName: string
  lineName: string
  year: number
  plate: string
  municipalityName: string
  type: string
  service: ServiceType
  modality: string | null
  modalityDetails: ModalityDetails | null
  currentKm: number | null
  status: string
  isInUserName: boolean | null
  coverPhotoId: string | null
  photoIds: string[]
  vehicleClass: string
  fuel: FuelType
  displacementCc: number | null
  color: string | null
  registrationDate: string | null
  purchaseDate: string | null
  purchasePrice: number | null
  taxAppraisal: number | null
  /** Informative only (straight line, KB §10); null without purchase price and date. */
  estimatedValue: number | null
  monthlyLegalCost: number | null
  assignedPeople: AssignedPerson[]
}

/** A current assignment, main driver first (BC-08). */
export interface AssignedPerson {
  personId: string
  fullName: string
  role: AssignmentRole
}

export type AssignmentRole = 'MainDriver' | 'RelayDriver' | 'Helper'

/** Body of `PATCH /api/vehicles/{id}`: only what is not on the card (D-34). */
export interface VehicleChanges {
  purchaseDate: string | null
  purchasePrice: number | null
  taxAppraisal: number | null
}

/** Body of `POST /api/vehicles/{id}/modality`: the previous modality stays in the history. */
export interface ModalityChange {
  modality: string
  modalityDetails: ModalityDetails | null
  validFrom: string | null
}

/** Body of `POST /api/vehicles/{id}/card`: the card fields as for a new vehicle, without km or purchase (D-34). */
export type RegistrationCardReplacement = Pick<
  NewVehicle,
  | 'cardReadingId'
  | 'plate'
  | 'vehicleClass'
  | 'service'
  | 'brand'
  | 'line'
  | 'year'
  | 'displacementCc'
  | 'fuel'
  | 'type'
  | 'modality'
  | 'modalityDetails'
  | 'registrationMunicipalityId'
  | 'isInMyName'
>
