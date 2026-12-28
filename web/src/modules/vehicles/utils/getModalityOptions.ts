import type { ServiceType } from '@/shared/models/serviceType'
import type { ModalityEntry, VehicleCatalog } from '../models/vehicleCatalog'

/** The modalities that fit the card's service and the chosen type; none until both are known. */
export function getModalityOptions(
  vehicleCatalog: VehicleCatalog,
  service: ServiceType | null,
  type: string | null,
): ModalityEntry[] {
  if (service === null || type === null) {
    return []
  }
  const modalityOptions = vehicleCatalog.modalities.filter((modality) => {
    return modality.service === service && modality.types.includes(type)
  })
  return modalityOptions
}
