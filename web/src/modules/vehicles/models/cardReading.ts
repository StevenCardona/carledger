import type { ServiceType } from '@/shared/models/serviceType'

/** `POST /api/vehicles/card-readings`: what the AI read on the registration card. The owner is never returned. */
export interface CardReading {
  readingId: string
  fields: RegistrationCardFields
  /** One entry: the type is fixed; two (a truck): the user picks one. */
  typeOptions: VehicleTypeOption[]
  suggestedMunicipalityId: string | null
  suggestedMunicipalityName: string | null
  /** Must-match fields the AI could not read: the vehicle cannot be created until another photo reads them. */
  unreadFields: MustMatchField[]
}

/** The card fields; a field with a value is locked in the form, a null one is editable. */
export interface RegistrationCardFields {
  plate: string | null
  vehicleClass: string | null
  service: ServiceType | null
  brand: string | null
  line: string | null
  year: number | null
  displacementCc: number | null
  fuel: FuelType | null
  color: string | null
  bodyType: string | null
  capacity: number | null
  engineNumber: string | null
  vin: string | null
  serialNumber: string | null
  chassisNumber: string | null
  transitLicenceNumber: string | null
  transitAuthority: string | null
  registrationDate: string | null
}

export interface VehicleTypeOption {
  code: string
  name: string
}

export type FuelType = 'Gasoline' | 'Diesel' | 'NaturalGas' | 'Electric' | 'Hybrid' | 'GasolineNaturalGas'

/** Fields that must equal the card (KB §5.2); displacement and fuel only when the card shows them. */
export type MustMatchField =
  'plate' | 'vehicleClass' | 'service' | 'brand' | 'line' | 'year' | 'displacementCc' | 'fuel'
