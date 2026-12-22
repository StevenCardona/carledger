import type { CardReading } from '../models/cardReading'
import type { VehicleDetail } from '../models/vehicleDetail'
import type { VehicleFormValues } from '../schemas/vehicleFormSchema'
import { toModalityDetailTexts } from './toModalityDetails'
import { toVehicleFormValues } from './toVehicleFormValues'

/**
 * The form after reading a new card for an existing vehicle: the card fields, and the vehicle's own type,
 * modality and km so nothing it already has must be typed again (km is not sent, D-34).
 */
export function toCardReplacementFormValues(cardReading: CardReading, vehicle: VehicleDetail): VehicleFormValues {
  const formValues = toVehicleFormValues(cardReading)
  const typeStillFits = cardReading.typeOptions.some((typeOption) => {
    return typeOption.code === vehicle.type
  })
  const sameService = cardReading.fields.service === null || cardReading.fields.service === vehicle.service
  const keepsModality = typeStillFits && sameService && vehicle.modality !== null

  return {
    ...formValues,
    type: typeStillFits ? vehicle.type : formValues.type,
    km: String(vehicle.currentKm ?? 0),
    modality: keepsModality ? vehicle.modality : formValues.modality,
    ...(keepsModality ? toModalityDetailTexts(vehicle.modalityDetails) : {}),
  }
}
