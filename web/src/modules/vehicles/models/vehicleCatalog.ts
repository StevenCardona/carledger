import type { ServiceType } from '@/shared/models/serviceType'

/** `GET /api/catalog/vehicle-types`: the vehicle types of v1 and what each one can do. */
export interface VehicleCatalog {
  types: VehicleTypeEntry[]
  modalities: ModalityEntry[]
}

export interface VehicleTypeEntry {
  code: string
  /** Spanish name, ready to show ("Carro", "Camión doble troque"). */
  name: string
  group: string
  classes: string[]
  services: ServiceType[]
}

/** What a vehicle does ("¿A qué se dedica?"): allowed for one service and some types. */
export interface ModalityEntry {
  code: string
  name: string
  service: ServiceType
  types: string[]
  /** Optional details this modality asks for. */
  extraData: ModalityDetailName[]
  /** The usual fixed quota of this modality, proposed in Cuotas (BC-10). */
  suggestedQuota: SuggestedQuota
  /** Public service: an affiliation fee ("rodamiento") is usual. */
  suggestsRodamiento: boolean
}

export type SuggestedQuota = 'None' | 'DriverDailyOrWeekly' | 'MonthlyPerClient' | 'OneOffIncomes' | 'RentalByDays'

export type ModalityDetailName =
  'platforms' | 'company' | 'route' | 'internalNumber' | 'operationCardNumber' | 'clients'
